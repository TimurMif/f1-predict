namespace F1Predict.Contracts.Dto;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Класс Dto для редактирования Пользователей
/// </summary>
public record UserEditDto
{
    /// <summary>
    /// Ник
    /// </summary>
    [Required(ErrorMessage = "Ник обязателен")]
    [StringLength(32, MinimumLength = 2, ErrorMessage = "Ник: от 2 до 32 символов")]
    public required string Nickname { get; init; }

    /// <summary>
    /// Id во ВКонтакте. Задаётся при регистрации, при изменении профиля игнорируется.
    /// </summary>
    [StringLength(64, ErrorMessage = "VkId: не более 64 символов")]
    public string? VkId { get; init; }

    /// <summary>
    /// Id в Telegram. Задаётся при регистрации, при изменении профиля игнорируется.
    /// </summary>
    [StringLength(64, ErrorMessage = "TelegramId: не более 64 символов")]
    public string? TelegramId { get; init; }
}