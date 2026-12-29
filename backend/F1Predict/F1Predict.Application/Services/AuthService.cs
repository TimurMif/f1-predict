using F1Predict.Application.Exceptions;
using F1Predict.Application.Interfaces;
using F1Predict.Application.Mapping;
using F1Predict.Contracts.Dto;
using F1Predict.Contracts.ServiceInterfaces;
using F1Predict.Domain.Models;

namespace F1Predict.Application.Services;

/// <summary>
/// Сервис входа через внешние провайдеры
/// </summary>
public class AuthService(IRepository<User> userRepository) : IAuthService
{
    private const int MinNicknameLength = 2;
    private const int MaxNicknameLength = 32;

    /// <summary>
    /// Находит пользователя или создаёт нового с ником из имени в профиле провайдера
    /// </summary>
    public async Task<SignInResultDto> SignInAsync(ExternalIdentityDto identity)
    {
        var users = await userRepository.GetAllAsync();
        var user = FindUser(users, identity);
        if (user is not null)
            return new SignInResultDto { User = user.ToDto(), IsNewUser = false };

        var created = await userRepository.AddAsync(new User
        {
            Nickname = BuildNickname(identity.DisplayName),
            VkId = identity.Provider == AuthProvider.Vk ? identity.ExternalId : null,
            TelegramId = identity.Provider == AuthProvider.Telegram ? identity.ExternalId : null
        });

        return new SignInResultDto { User = created.ToDto(), IsNewUser = true };
    }

    /// <summary>
    /// Привязывает второй способ входа к профилю
    /// </summary>
    public async Task<UserDto> LinkAsync(int userId, ExternalIdentityDto identity)
    {
        var user = await userRepository.GetByIdAsync(userId)
                   ?? throw new NotFoundException($"Пользователь с Id={userId} не найден");

        var owner = FindUser(await userRepository.GetAllAsync(), identity);
        if (owner is not null && owner.Id != userId)
            throw new ConflictException("Этот аккаунт уже привязан к другому пользователю");

        switch (identity.Provider)
        {
            case AuthProvider.Vk:
                if (user.VkId is not null && user.VkId != identity.ExternalId)
                    throw new ConflictException("К вашему профилю уже привязан другой аккаунт ВКонтакте");
                user.VkId = identity.ExternalId;
                break;

            case AuthProvider.Telegram:
                if (user.TelegramId is not null && user.TelegramId != identity.ExternalId)
                    throw new ConflictException("К вашему профилю уже привязан другой аккаунт Telegram");
                user.TelegramId = identity.ExternalId;
                break;

            default:
                throw new BadRequestException("Неподдерживаемый способ входа");
        }

        await userRepository.UpdateAsync(user);
        return user.ToDto();
    }

    private static User? FindUser(IEnumerable<User> users, ExternalIdentityDto identity) =>
        identity.Provider switch
        {
            AuthProvider.Vk => users.FirstOrDefault(u => u.VkId == identity.ExternalId),
            AuthProvider.Telegram => users.FirstOrDefault(u => u.TelegramId == identity.ExternalId),
            _ => throw new BadRequestException("Неподдерживаемый способ входа")
        };

    private static string BuildNickname(string displayName)
    {
        var nickname = displayName.Trim();
        if (nickname.Length > MaxNicknameLength)
            nickname = nickname[..MaxNicknameLength];

        return nickname.Length < MinNicknameLength ? "Игрок" : nickname;
    }
}