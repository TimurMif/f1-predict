namespace F1Predict.Contracts.Dto;

public record SeasonResetSummaryDto
{
    /// <summary>
    /// Сезон, для которого пересчитаны очки
    /// </summary>
    public int Season { get; init; }

    public int UsersUpdated { get; init; }
    public int MembershipsUpdated { get; init; }
}