using System.ComponentModel.DataAnnotations.Schema;

namespace F1Predict.Domain.Models;

/// <summary>
/// Класс для титулов пользователя в чемпионате прогнозов
/// </summary>
[Table("titles")]
public class Title
{
    /// <summary>
    /// Уникальный идентификатор
    /// </summary>
    [Column("id")]
    public int Id { get; set; }
    
    /// <summary>
    /// Идентификатор пользователя
    /// </summary>
    [Column("user_id")]
    public int UserId { get; set; }
    
    /// <summary>
    /// Навигационное свойство пользователя
    /// </summary>
    public required User User { get; set; }
    
    /// <summary>
    /// Год, когда получен титул
    /// </summary>
    [Column("year")]
    public required int Year { get; set; }
}