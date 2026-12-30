using System.ComponentModel.DataAnnotations.Schema;

namespace F1Predict.Domain.Models;

/// <summary>
/// Класс, который описывает прогноз на сессию F1
/// </summary>
[Table("predictions")]
public class Prediction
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
    /// Идентификатор сессии
    /// </summary>
    [Column("session_id")]
    public int SessionId { get; set; }
    
    /// <summary>
    /// Навигационное свойство сессии
    /// </summary>
    public required Session Session { get; set; }
    
    /// <summary>
    /// Идентификатор пилота, которые будет первым
    /// </summary>
    [Column("driver_top_one_id")]
    public int DriverTopOneId { get; set; }
    
    /// <summary>
    /// Навигационное свойство пилота, который будет первым
    /// </summary>
    public required Driver DriverTopOne { get; set; }
    
    /// <summary>
    /// Идентификатор пилота, который будет вторым
    /// </summary>
    [Column("driver_top_two_id")]
    public int DriverTopTwoId { get; set; }
    
    /// <summary>
    /// Навигационное свойство пилота, который будет вторым
    /// </summary>
    public required Driver DriverTopTwo { get; set; }
    
    /// <summary>
    /// Идентификатор пилота, которые будет третьим
    /// </summary>
    [Column("driver_top_three_id")]
    public int DriverTopThreeId { get; set; }
    
    /// <summary>
    /// Навигационное свойство пилота, который будет третьим
    /// </summary>
    public required Driver DriverTopThree { get; set; }
    
    /// <summary>
    /// Лучшее время сессии
    /// </summary>
    [Column("best_session_lap_time_ms")]
    public int? BestSessionLapTimeMs { get; set; }
    
    /// <summary>
    /// Подсчитанное количество очков за этот прогноз
    /// </summary>
    [Column("total_points")]
    public int TotalPointsForThisPrediction { get; set; }
    
    /// <summary>
    /// Когда был создан прогноз
    /// </summary>
    [Column("created")]
    public DateTime Created { get; set; }
    
    /// <summary>
    /// Когда он был последний раз отредактирован
    /// </summary>
    [Column("edited")]
    public DateTime? Edited { get; set; }
}