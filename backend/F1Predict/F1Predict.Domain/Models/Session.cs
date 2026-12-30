using System.ComponentModel.DataAnnotations.Schema;

namespace F1Predict.Domain.Models;

/// <summary>
/// Класс, который описывает любую сессию этапа F1
/// </summary>
[Table("sessions")]
public class Session
{
    /// <summary>
    /// Уникальный идентификатор
    /// </summary>
    [Column("id")]
    public int Id { get; set; }
    
    /// <summary>
    /// Название сессии
    /// </summary>
    [Column("name")]
    public required string Name { get; set; }
    
    /// <summary>
    /// Идентификатор Гран При
    /// </summary>
    [Column("grand_prix_id")]
    public int GrandPrixId { get; set; }
    
    /// <summary>
    /// Навигационное свойство Гран при
    /// </summary>
    public required GrandPrix GrandPrix { get; set; }
    
    /// <summary>
    /// Тип сессии
    /// </summary>
    [Column("type")]
    public SessionType Type { get; set; }
    
    /// <summary>
    /// Начало сессии
    /// </summary>
    [Column("date_start")]
    public DateTime DateStart { get; set; }
    
    /// <summary>
    /// Конец сессии
    /// </summary>
    [Column("date_end")]
    public DateTime DateEnd { get; set; }
    
    /// <summary>
    /// Статус сессии: запланирована, прошла, отменена, сейчас идет
    /// </summary>
    [Column("status")]
    public required SessionStatus Status { get; set; }
    
    /// <summary>
    /// Результаты всех пилотов в сессии
    /// </summary>
    public ICollection<DriverResult> Results { get; set; }= new List<DriverResult>();
}