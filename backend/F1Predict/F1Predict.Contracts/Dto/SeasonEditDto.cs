namespace F1Predict.Contracts.Dto;

public record SeasonEditDto
{
    /// <summary>
    /// Календарь внесён полностью (отмечено администратором)
    /// </summary>
    public bool IsCalendarComplete { get; init; }
}