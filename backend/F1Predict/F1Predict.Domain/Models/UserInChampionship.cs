using System.ComponentModel.DataAnnotations.Schema;

namespace F1Predict.Domain.Models;

/// <summary>
/// Класс-профиль пользователя внутри чемпионата.
/// Здесь отдельный счетчик очков, который существует только внутри чемпионата.
/// </summary>
[Table("user_in_championships")]
public class UserInChampionship
{
    /// <summary>
    /// Уникальный идентификатор
    /// </summary>
    [Column("id")]
    public int Id { get; set; }
    
    /// <summary>
    /// Идентификатор чемпионата
    /// </summary>
    [Column("championship_id")]
    public int ChampionshipId { get; set; }
    
    /// <summary>
    /// Навигационное свойство пользовательского чемпионата
    /// </summary>
    public required UsersChampionship Championship { get; set; }
    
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
    /// Очки набранные игроком за его прогнозы, пока он находился в чемпионате
    /// </summary>
    [Column("total_points")]
    public int TotalPoints { get; set; }
    
    /// <summary>
    /// Когда пользователь присоединился к чемпионату
    /// </summary>
    [Column("joined_at")]
    public required DateTime JoinedAt { get; set; }
}