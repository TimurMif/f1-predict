using System.Text.Json;
using F1Predict.Application.Exceptions;
using F1Predict.Contracts.Dto;
using F1Predict.Domain.Models;
using Microsoft.Extensions.Options;

namespace F1Predict.Api.Authentication;

/// <summary>
/// Обмен кода VK ID на токен и получение профиля пользователя
/// </summary>
public class VkAuthClient(HttpClient httpClient, IOptions<VkAuthOptions> options)
{
    private const string TokenUrl = "https://id.vk.com/oauth2/auth";
    private const string UserInfoUrl = "https://id.vk.com/oauth2/user_info";

    public async Task<ExternalIdentityDto> ExchangeCodeAsync(VkLoginDto dto, CancellationToken cancellationToken)
    {
        var settings = options.Value;
        if (string.IsNullOrWhiteSpace(settings.ClientId) || string.IsNullOrWhiteSpace(settings.RedirectUri))
            throw new InvalidOperationException("Vk:ClientId и Vk:RedirectUri не настроены");

        // 1. код подтверждения -> токен доступа (redirect_uri берём из настроек, а не от клиента)
        var tokenJson = await PostFormAsync(TokenUrl, new Dictionary<string, string>
        {
            ["grant_type"] = "authorization_code",
            ["code"] = dto.Code,
            ["code_verifier"] = dto.CodeVerifier,
            ["client_id"] = settings.ClientId,
            ["device_id"] = dto.DeviceId,
            ["redirect_uri"] = settings.RedirectUri,
            ["state"] = dto.State
        }, cancellationToken);

        using var tokenDocument = JsonDocument.Parse(tokenJson);
        if (!tokenDocument.RootElement.TryGetProperty("access_token", out var accessToken))
            throw new UnauthorizedException("ВКонтакте не подтвердил вход");

        // 2. токен доступа -> профиль пользователя
        var userJson = await PostFormAsync(UserInfoUrl, new Dictionary<string, string>
        {
            ["client_id"] = settings.ClientId,
            ["access_token"] = accessToken.AsString()
        }, cancellationToken);

        using var userDocument = JsonDocument.Parse(userJson);
        if (!userDocument.RootElement.TryGetProperty("user", out var user) ||
            !user.TryGetProperty("user_id", out var userId))
            throw new UnauthorizedException("ВКонтакте не вернул данные профиля");

        var firstName = user.TryGetProperty("first_name", out var name) ? name.AsString() : "";

        return new ExternalIdentityDto
        {
            Provider = AuthProvider.Vk,
            ExternalId = userId.AsString(),
            DisplayName = firstName
        };
    }

    private async Task<string> PostFormAsync(
        string url, Dictionary<string, string> form, CancellationToken cancellationToken)
    {
        using var response = await httpClient.PostAsync(url, new FormUrlEncodedContent(form), cancellationToken);
        if (!response.IsSuccessStatusCode)
            throw new UnauthorizedException("ВКонтакте не подтвердил вход");

        return await response.Content.ReadAsStringAsync(cancellationToken);
    }
}