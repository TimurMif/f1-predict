using System.ComponentModel.DataAnnotations.Schema;

namespace F1Predict.Domain.Models;

/// <summary>
/// Класс, описывающий пользовательский чемпионат
/// </summary>
[Table("users_championships")]
public class UsersChampionship
{
    /// <summary>
    /// Уникальный идентификатор
    /// </summary>
    [Column("id")]
    public int Id { get; set; }
    
    /// <summary>
    /// Год, когда проводится чемпионат
    /// </summary>
    [Column("year")]
    public int Year { get; set; }
    
    /// <summary>
    /// Пользователь-хост который создал чемпионат для других пользователей
    /// </summary>
    [Column("created_by_user_id")]
    public int CreatedByUserId { get; set; }
    
    /// <summary>
    /// Навигационное свойство пользователя-создателя
    /// </summary>
    public required User CreatedByUser { get; set; }
   
    /// <summary>
    /// Обязательный 6-значный пригласительный код
    /// </summary>
    [Column("invite_code")]
    public required string InviteCode { get; set; }
    
    /// <summary>
    /// Пользователи, которые учатвуют в этом чемпионате
    /// </summary>
    public ICollection<UserInChampionship> Users { get; set; } = new List<UserInChampionship>();
    
}