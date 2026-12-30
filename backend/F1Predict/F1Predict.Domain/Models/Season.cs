using System.ComponentModel.DataAnnotations.Schema;

namespace F1Predict.Domain.Models;

/// <summary>
/// Состояние сезона. Строка создаётся, когда администратор впервые отмечает календарь сезона
/// </summary>
[Table("seasons")]
public class Season
{
    /// <summary>
    /// Уникальный идентификатор
    /// </summary>
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// Год сезона (соответствует GrandPrix.Year)
    /// </summary>
    [Column("year")]
    public int Year { get; set; }

    /// <summary>
    /// Календарь сезона внесён полностью (ставит администратор); только тогда можно выдавать титулы
    /// </summary>
    [Column("is_calendar_complete")]
    public bool IsCalendarComplete { get; set; }

    /// <summary>
    /// Когда выданы титулы чемпионов (null — ещё не выданы)
    /// </summary>
    [Column("titles_awarded_at")]
    public DateTime? TitlesAwardedAt { get; set; }
}