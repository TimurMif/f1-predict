using System.ComponentModel.DataAnnotations.Schema;

namespace F1Predict.Domain.Models;

/// <summary>
/// Класс для пилота формулы.
/// </summary>
[Table("drivers")]
public class Driver
{
    /// <summary>
    /// Уникальный идентификатор
    /// </summary>
    [Column("id")]
    public int Id { get; set; }
    
    /// <summary>
    /// Имя
    /// </summary>
    [Column("first_name")]
    public required string FirstName { get; set; }
    
    /// <summary>
    /// Фамилия
    /// </summary>
    [Column("last_name")]
    public required string LastName { get; set; }
    
    /// <summary>
    /// Номер
    /// </summary>
    [Column("number")]
    public required string Number { get; set; }
    
    /// <summary>
    /// Национальность
    /// </summary>
    [Column("nationality")]
    public required string Nationality { get; set; }
    
    /// <summary>
    /// Заработанные очки
    /// </summary>
    [Column("points")]
    public int Points { get; set; }
    
    /// <summary>
    /// Идентификатор команды
    /// </summary>
    [Column("constructor_id")]
    public int ConstructorId { get; set; }
    
    /// <summary>
    /// Навигационное свойство команды
    /// </summary>
    public required Constructor Constructor { get; set; }
}