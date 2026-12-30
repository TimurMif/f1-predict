using System.ComponentModel.DataAnnotations.Schema;

namespace F1Predict.Domain.Models;

/// <summary>
/// Класс, который описывает результат конкретного пилота в конкретной сессии
/// </summary>
[Table("driver_results")]
public class DriverResult
{
    /// <summary>
    /// Уникальный идентификатор
    /// </summary>
    [Column("id")]
    public int Id { get; set; }
    
    /// <summary>
    /// Идентификатор сессии
    /// </summary>
    [Column("session_id")]
    public int SessionId { get; set; }
    
    /// <summary>
    /// Навигационное свойство сессии
    /// </summary>
    public required Session Session { get; set; }
    
    /// <summary>
    /// Идентификатор пилота
    /// </summary>
    [Column("driver_id")]
    public int DriverId { get; set; }
    
    /// <summary>
    /// Навигационное свойство пилота
    /// </summary>
    public required Driver Driver { get; set; }

    /// <summary>
    /// Итоговая позиция в сессии (1 = победитель или поул)
    /// </summary>
    [Column("position")]
    public int Position { get; set; }

    /// <summary>
    /// Лучшее время круга пилота в сессии, в миллисекундах
    /// </summary>
    [Column("best_lap_time_ms")]
    public int? BestLapTimeMs { get; set; }
}