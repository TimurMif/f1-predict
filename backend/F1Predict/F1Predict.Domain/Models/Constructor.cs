using System.ComponentModel.DataAnnotations.Schema;

namespace F1Predict.Domain.Models;


/// <summary>
/// Класс для команды формулы.
/// </summary>
[Table("constructors")]
public class Constructor
{
    /// <summary>
    /// Уникальный идентификатор
    /// </summary>
    [Column("id")]
    public int Id { get; set; }
    
    /// <summary>
    /// Название команды
    /// </summary>
    [Column("name")]
    public required string Name { get; set; }
    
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
}