using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using F1Predict.Application.Exceptions;
using F1Predict.Contracts.Dto;
using F1Predict.Domain.Models;
using Microsoft.Extensions.Options;

namespace F1Predict.Api.Authentication;

/// <summary>
/// Проверяет подпись данных Telegram Login Widget
/// </summary>
public class TelegramAuthVerifier(IOptions<TelegramAuthOptions> options, TimeProvider timeProvider)
{
    public ExternalIdentityDto Verify(IReadOnlyDictionary<string, JsonElement> data)
    {
        if (!data.TryGetValue("hash", out var hashElement))
            throw new UnauthorizedException("В данных Telegram нет подписи");
        var hash = hashElement.AsString();

        // подписываются все полученные поля, кроме самой подписи
        var fields = data
            .Where(item => item.Key != "hash" && item.Value.ValueKind != JsonValueKind.Null)
            .ToDictionary(item => item.Key, item => item.Value.AsString());

        var expected = Encoding.ASCII.GetBytes(ComputeHash(fields));
        var actual = Encoding.ASCII.GetBytes(hash.ToLowerInvariant());
        if (!CryptographicOperations.FixedTimeEquals(expected, actual))
            throw new UnauthorizedException("Подпись Telegram не прошла проверку");

        if (!fields.TryGetValue("auth_date", out var authDateText) || !long.TryParse(authDateText, out var authDate))
            throw new UnauthorizedException("В данных Telegram нет даты авторизации");

        // защита от повторного использования старых данных
        var age = timeProvider.GetUtcNow().ToUnixTimeSeconds() - authDate;
        if (age > options.Value.MaxAuthAgeSeconds || age < -60)
            throw new UnauthorizedException("Данные Telegram устарели — войдите заново");

        if (!fields.TryGetValue("id", out var id) || string.IsNullOrWhiteSpace(id))
            throw new UnauthorizedException("В данных Telegram нет идентификатора пользователя");

        fields.TryGetValue("username", out var username);
        fields.TryGetValue("first_name", out var firstName);

        return new ExternalIdentityDto
        {
            Provider = AuthProvider.Telegram,
            ExternalId = id,
            DisplayName = !string.IsNullOrWhiteSpace(username) ? username : firstName ?? ""
        };
    }

    /// <summary>
    /// Считает подпись по правилам Telegram: HMAC-SHA256 от строки "key=value" по алфавиту
    /// с ключом SHA256(токен бота)
    /// </summary>
    public string ComputeHash(IReadOnlyDictionary<string, string> fields)
    {
        var botToken = options.Value.BotToken;
        if (string.IsNullOrWhiteSpace(botToken))
            throw new InvalidOperationException("Telegram:BotToken не настроен");

        var dataCheckString = string.Join('\n',
            fields.OrderBy(item => item.Key, StringComparer.Ordinal)
                  .Select(item => $"{item.Key}={item.Value}"));

        var secretKey = SHA256.HashData(Encoding.UTF8.GetBytes(botToken));
        var hash = HMACSHA256.HashData(secretKey, Encoding.UTF8.GetBytes(dataCheckString));
        return Convert.ToHexStringLower(hash);
    }
}