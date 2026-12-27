namespace F1Predict.Domain.Models;

/// <summary>
/// Состояние сезона. Строка создаётся, когда администратор впервые отмечает календарь сезона
/// </summary>
public class Season
{
    public int Id { get; set; }

    /// <summary>
    /// Год сезона (соответствует GrandPrix.Year)
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Календарь сезона внесён полностью (ставит администратор); только тогда можно выдавать титулы
    /// </summary>
    public bool IsCalendarComplete { get; set; }

    /// <summary>
    /// Когда выданы титулы чемпионов (null — ещё не выданы)
    /// </summary>
    public DateTime? TitlesAwardedAt { get; set; }
}