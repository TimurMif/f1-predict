using System.ComponentModel.DataAnnotations.Schema;

namespace F1Predict.Domain.Models;

/// <summary>
/// Класс, который описывает один этап F1
/// </summary>
[Table("grand_prix")]
public class GrandPrix
{
    /// <summary>
    /// Уникальный идентификатор
    /// </summary>
    [Column("id")]
    public int Id { get; set; }
    
    /// <summary>
    /// Название Гран При
    /// </summary>
    [Column("name")]
    public required string Name { get; set; }
    
    /// <summary>
    /// Название трассы
    /// </summary>
    [Column("circuit_name")]
    public required string CircuitName { get; set; }
    
    /// <summary>
    /// Название страны
    /// </summary>
    [Column("country")]
    public required string Country { get; set; }
    
    /// <summary>
    /// Порядковый номер этапа
    /// </summary>
    [Column("round_number")]
    public required int RoundNumber { get; set; }
    
    /// <summary>
    /// Год, когда проводится Гран При
    /// </summary>
    [Column("year")]
    public required int Year { get; set; }
    
    /// <summary>
    /// Навигационное свойство списка входящих сессий
    /// </summary>
    public ICollection<Session> Sessions { get; set; } = new List<Session>();
}