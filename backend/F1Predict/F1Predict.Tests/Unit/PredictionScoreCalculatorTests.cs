using F1Predict.Domain.Models;
using F1Predict.Domain.Scoring;
using FluentAssertions;
using Xunit;

namespace F1Predict.Tests.Unit;

public class PredictionScoreCalculatorTests
{
    private const int PredictedLapMs = 84_758; // 1:24.758

    // ===== Подиум =====

    [Fact]
    public void PerfectPodium_Scores6Points()
    {
        var session = TestModels.Session();
        var prediction = TestModels.Prediction(session, top1: 1, top2: 2, top3: 3);
        DriverResult[] results =
        [
            TestModels.Result(session, driverId: 1, position: 1),
            TestModels.Result(session, driverId: 2, position: 2),
            TestModels.Result(session, driverId: 3, position: 3)
        ];

        var points = PredictionScoreCalculator.Calculate(prediction, results, SessionType.Race);

        points.Should().Be(6); // 2 + 2 + 2
    }

    [Fact]
    public void ExampleFromSpec_HamiltonOffByOne_Scores5Points()
    {
        // Пример из ТЗ: прогноз Ферстаппен–Леклер–Хэмилтон,
        // итоги: 1 Ферстаппен, 2 Леклер, 3 Норрис, 4 Хэмилтон → 2+2+1 = 5
        var session = TestModels.Session();
        var prediction = TestModels.Prediction(session, top1: 1, top2: 2, top3: 3);
        DriverResult[] results =
        [
            TestModels.Result(session, driverId: 1, position: 1),
            TestModels.Result(session, driverId: 2, position: 2),
            TestModels.Result(session, driverId: 4, position: 3),
            TestModels.Result(session, driverId: 3, position: 4)
        ];

        var points = PredictionScoreCalculator.Calculate(prediction, results, SessionType.Race);

        points.Should().Be(5);
    }

    [Theory]
    [InlineData(1, 2)] // точная позиция
    [InlineData(2, 1)] // смещение вниз на 1
    [InlineData(3, 0)] // смещение на 2 — уже ничего
    [InlineData(10, 0)] // далеко за пределами подиума
    public void PredictedWinner_AtVariousPositions_ScoresByShift(int actualPosition, int expected)
    {
        var session = TestModels.Session();
        var prediction = TestModels.Prediction(session, top1: 1, top2: 2, top3: 3);
        // В результатах только пилот №1: остальные прогнозы не находят пилота → 0
        DriverResult[] results = [TestModels.Result(session, driverId: 1, position: actualPosition)];

        var points = PredictionScoreCalculator.Calculate(prediction, results, SessionType.Race);

        points.Should().Be(expected);
    }

    [Fact]
    public void FirstTwoSwapped_Scores4Points()
    {
        var session = TestModels.Session();
        var prediction = TestModels.Prediction(session, top1: 1, top2: 2, top3: 3);
        DriverResult[] results =
        [
            TestModels.Result(session, driverId: 2, position: 1), // 1 (прогноз P2)
            TestModels.Result(session, driverId: 1, position: 2), // 1 (прогноз P1)
            TestModels.Result(session, driverId: 3, position: 3)  // 2
        ];

        var points = PredictionScoreCalculator.Calculate(prediction, results, SessionType.Race);

        points.Should().Be(4);
    }

    [Fact]
    public void EmptyResults_ScoreZero()
    {
        var session = TestModels.Session();
        var prediction = TestModels.Prediction(session, 1, 2, 3, lapMs: PredictedLapMs);

        var points = PredictionScoreCalculator.Calculate(prediction, [], SessionType.Qualifying);

        points.Should().Be(0);
    }

    // ===== Время круга =====

    // Правило: |прогноз − лучший круг сессии| ≤ 100 мс → 2 очка, иначе 0. Граница включительно.
    [Theory]
    [InlineData(84_758, 2)] // diff 0   → точное попадание
    [InlineData(84_658, 2)] // diff 100 → граница допуска, ещё очки (факт быстрее)
    [InlineData(84_858, 2)] // diff 100 в другую сторону (факт медленнее)
    [InlineData(84_657, 0)] // diff 101 → на 1 мс мимо
    [InlineData(84_859, 0)] // diff 101 в другую сторону
    [InlineData(84_258, 0)] // diff 500 → далеко мимо
    [InlineData(85_258, 0)] // diff 500, факт медленнее прогноза
    public void LapTime_AtToleranceBoundary_ScoresExpectedPoints(int actualBestMs, int expected)
    {
        var session = TestModels.Session(type: SessionType.Qualifying);
        // Пилоты 10–12 отсутствуют в результатах: подиум даёт 0, изолируем время круга
        var prediction = TestModels.Prediction(session, 10, 11, 12, lapMs: PredictedLapMs);
        DriverResult[] results =
        [
            TestModels.Result(session, driverId: 1, position: 1, bestLapMs: actualBestMs),
            TestModels.Result(session, driverId: 2, position: 2)
        ];

        var points = PredictionScoreCalculator.Calculate(prediction, results, SessionType.Qualifying);

        points.Should().Be(expected);
    }

    [Fact]
    public void LapTime_ComparedToFastestLapOfSession_NotToWinnerLap()
    {
        var session = TestModels.Session(type: SessionType.Qualifying);
        var prediction = TestModels.Prediction(session, 10, 11, 12, lapMs: PredictedLapMs);
        DriverResult[] results =
        [
            TestModels.Result(session, driverId: 1, position: 1, bestLapMs: 90_000), // победитель медленнее
            TestModels.Result(session, driverId: 2, position: 2, bestLapMs: PredictedLapMs) // лучший круг — у P2
        ];

        var points = PredictionScoreCalculator.Calculate(prediction, results, SessionType.Qualifying);

        points.Should().Be(2);
    }

    [Fact]
    public void NoLapPrediction_ScoresPodiumOnly()
    {
        var session = TestModels.Session(type: SessionType.Qualifying);
        var prediction = TestModels.Prediction(session, 1, 2, 3, lapMs: null);
        DriverResult[] results =
        [
            TestModels.Result(session, 1, 1, PredictedLapMs),
            TestModels.Result(session, 2, 2),
            TestModels.Result(session, 3, 3)
        ];

        var points = PredictionScoreCalculator.Calculate(prediction, results, SessionType.Qualifying);

        points.Should().Be(6);
    }

    [Fact]
    public void ResultsWithoutLapTimes_ScoresPodiumOnly()
    {
        var session = TestModels.Session(type: SessionType.Qualifying);
        var prediction = TestModels.Prediction(session, 1, 2, 3, lapMs: PredictedLapMs);
        DriverResult[] results =
        [
            TestModels.Result(session, 1, 1),
            TestModels.Result(session, 2, 2),
            TestModels.Result(session, 3, 3)
        ];

        var points = PredictionScoreCalculator.Calculate(prediction, results, SessionType.Qualifying);

        points.Should().Be(6);
    }

    [Theory]
    [InlineData(SessionType.FreePractice, 6)]     // время не считается
    [InlineData(SessionType.Race, 6)]             // время не считается
    [InlineData(SessionType.Sprint, 6)]           // время не считается
    [InlineData(SessionType.Qualifying, 8)]       // +2 за попадание в допуск
    [InlineData(SessionType.SprintQualifying, 8)] // +2 за попадание в допуск
    public void LapTime_ScoredOnlyInQualifyingSessions(SessionType type, int expected)
    {
        var session = TestModels.Session(type: type);
        var prediction = TestModels.Prediction(session, 1, 2, 3, lapMs: PredictedLapMs);
        DriverResult[] results =
        [
            TestModels.Result(session, 1, 1, PredictedLapMs),
            TestModels.Result(session, 2, 2),
            TestModels.Result(session, 3, 3)
        ];

        var points = PredictionScoreCalculator.Calculate(prediction, results, type);

        points.Should().Be(expected);
    }
}