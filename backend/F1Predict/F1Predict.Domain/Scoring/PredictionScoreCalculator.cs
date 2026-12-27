using F1Predict.Domain.Models;

namespace F1Predict.Domain.Scoring;

/// <summary>
/// Правила начисления очков за прогноз. Чистая функция без обращения к хранилищу,
/// поэтому её легко проверять тестами.
/// </summary>
public static class PredictionScoreCalculator
{
    /// <summary>Очки за пилота, угаданного на точной позиции</summary>
    public const int ExactPositionPoints = 2;

    /// <summary>Очки за пилота, который финишировал на 1 позицию выше или ниже</summary>
    public const int OffByOnePoints = 1;

    /// <summary>Допустимая разница во времени круга (мс) и очки за неё; пороги идут по возрастанию.</summary>
    private static readonly (int MaxDifferenceMs, int Points)[] LapTimeTiers =
    [
        (50, 3),
        (200, 2),
        (500, 1),
    ];

    /// <summary>
    /// Считает очки за прогноз по результатам сессии.
    /// </summary>
    public static int Calculate(
        Prediction prediction,
        IReadOnlyCollection<DriverResult> results,
        SessionType sessionType)
    {
        var points = ScorePodium(prediction, results);

        if (IsLapTimeScored(sessionType))
            points += ScoreLapTime(prediction.BestSessionLapTimeMs, results);

        return points;
    }

    /// <summary>
    /// Время круга прогнозируется только в квалификациях.
    /// </summary>
    public static bool IsLapTimeScored(SessionType sessionType) =>
        sessionType is SessionType.Qualifying or SessionType.SprintQualifying;

    private static int ScorePodium(Prediction prediction, IReadOnlyCollection<DriverResult> results)
    {
        int[] predictedDrivers =
        [
            prediction.DriverTopOneId,
            prediction.DriverTopTwoId,
            prediction.DriverTopThreeId
        ];

        var points = 0;
        for (var i = 0; i < predictedDrivers.Length; i++)
        {
            var result = results.FirstOrDefault(r => r.DriverId == predictedDrivers[i]);
            if (result is null) continue;   // пилота нет в таблице результатов

            var difference = Math.Abs(result.Position - (i + 1));
            points += difference switch
            {
                0 => ExactPositionPoints,
                1 => OffByOnePoints,
                _ => 0
            };
        }

        return points;
    }

    private static int ScoreLapTime(int? predictedMs, IReadOnlyCollection<DriverResult> results)
    {
        if (predictedMs is null) return 0;

        var lapTimes = results
            .Where(r => r.BestLapTimeMs.HasValue)
            .Select(r => r.BestLapTimeMs!.Value)
            .ToList();
        if (lapTimes.Count == 0) return 0;

        var difference = Math.Abs(predictedMs.Value - lapTimes.Min());

        foreach (var (maxDifferenceMs, points) in LapTimeTiers)
        {
            if (difference <= maxDifferenceMs) return points;
        }

        return 0;
    }
}