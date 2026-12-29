using F1Predict.Contracts.Dto;

namespace F1Predict.Contracts.ServiceInterfaces;

/// <summary>
/// Интерфейс сервиса входа: поиск или создание пользователя по подтверждённой личности
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Находит пользователя по личности провайдера или создаёт нового
    /// </summary>
    public Task<SignInResultDto> SignInAsync(ExternalIdentityDto identity);

    /// <summary>
    /// Привязывает аккаунт провайдера к существующему пользователю
    /// </summary>
    public Task<UserDto> LinkAsync(int userId, ExternalIdentityDto identity);
}