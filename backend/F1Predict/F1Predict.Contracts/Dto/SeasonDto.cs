namespace F1Predict.Contracts.Dto;

public record SeasonDto
{
    /// <summary>
    /// Год сезона
    /// </summary>
    public int Year { get; init; }

    /// <summary>
    /// Календарь внесён полностью (отмечено администратором)
    /// </summary>
    public bool IsCalendarComplete { get; init; }

    /// <summary>
    /// В сезоне есть сессии и все они завершены или отменены
    /// </summary>
    public bool IsFinished { get; init; }

    /// <summary>
    /// Когда выданы титулы (null — ещё не выданы)
    /// </summary>
    public DateTime? TitlesAwardedAt { get; init; }
}