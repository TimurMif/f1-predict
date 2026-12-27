namespace F1Predict.Contracts.Dto;

public record ScoringSummaryDto
{
    public int SessionId { get; init; }

    /// <summary>Сколько прогнозов на сессию обработано</summary>
    public int PredictionsScored { get; init; }

    /// <summary>Сумма очков, начисленных за все прогнозы на сессию</summary>
    public int TotalPointsAwarded { get; init; }
}