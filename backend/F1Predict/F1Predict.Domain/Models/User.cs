using System.ComponentModel.DataAnnotations.Schema;

namespace F1Predict.Domain.Models;

/// <summary>
/// Класс для пользователя
/// </summary>
[Table("users")]
public class User
{
    /// <summary>
    /// Уникальный идентификатор
    /// </summary>
    [Column("id")]
    public int Id { get; set; }
    
    /// <summary>
    /// Ник
    /// </summary>
    [Column("nickname")]
    public required string Nickname { get; set; }
    
    /// <summary>
    /// Id для авторизаций по Vk
    /// </summary>
    [Column("vk_id")]
    public string? VkId { get; set; }
    
    /// <summary>
    /// Id для авторизаций по Telegram
    /// </summary>
    [Column("telegram_id")]
    public string? TelegramId { get; set; }
    
    /// <summary>
    /// Все прогнозы пользователя, изначально их нету.
    /// </summary>
    public ICollection<Prediction> Predictions { get; set; } = new List<Prediction>();
    
    /// <summary>
    /// Очки за сезон
    /// </summary>
    [Column("points")]
    public int Points { get; set; }
    
    /// <summary>
    /// Титулы чемпиона прогнозов у игрока, изначально их 0.
    /// </summary>
    public ICollection<Title> Titles { get; set; }= new List<Title>();
    
    /// <summary>
    /// Навигационное свойство чемпионата, в котором состоит пользователь
    /// </summary>
    public UserInChampionship? UserInChampionship { get; set; }
}