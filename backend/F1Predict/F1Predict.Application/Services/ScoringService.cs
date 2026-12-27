using F1Predict.Application.Exceptions;
using F1Predict.Application.Interfaces;
using F1Predict.Contracts.Dto;
using F1Predict.Contracts.ServiceInterfaces;
using F1Predict.Domain.Models;
using F1Predict.Domain.Scoring;

namespace F1Predict.Application.Services;

/// <summary>
/// Сервис подсчёта очков за прогнозы
/// </summary>
public class ScoringService(
    IRepository<Session> sessionRepository,
    IRepository<DriverResult> driverResultRepository,
    IRepository<Prediction> predictionRepository,
    IRepository<User> userRepository,
    IRepository<UserInChampionship> userInChampionshipRepository,
    IRepository<GrandPrix> grandPrixRepository,
    TimeProvider timeProvider) : IScoringService
{
    /// <summary>
    /// Сколько первых позиций должно быть в результатах: пилот на 4-м месте
    /// даёт очко тому, кто поставил его на 3-е
    /// </summary>
    private const int MinResultsRequired = 4;

    /// <summary>
    /// Подсчитывает или пересчитывает очки за прогнозы на сессию
    /// </summary>
    public async Task<ScoringSummaryDto> ScoreSessionAsync(int sessionId)
    {
        var session = await sessionRepository.GetByIdAsync(sessionId)
                      ?? throw new NotFoundException($"Сессия с Id={sessionId} не найдена");

        if (session.Status != SessionStatus.Completed)
            throw new ConflictException("Очки считаются только для завершённой сессии");

        var results = (await driverResultRepository.GetAllAsync())
            .Where(r => r.SessionId == sessionId)
            .ToList();

        var hasRequiredPositions = Enumerable.Range(1, MinResultsRequired)
            .All(position => results.Any(r => r.Position == position));
        if (!hasRequiredPositions)
            throw new ConflictException(
                $"Для подсчёта очков нужны результаты минимум первых {MinResultsRequired} позиций");

        var predictions = (await predictionRepository.GetAllAsync())
            .Where(p => p.SessionId == sessionId)
            .ToList();
        var memberships = await userInChampionshipRepository.GetAllAsync();
        var grandPrix = await grandPrixRepository.GetByIdAsync(session.GrandPrixId);
        var isCurrentSeason = grandPrix?.Year == timeProvider.GetUtcNow().Year;

        var totalAwarded = 0;
        foreach (var prediction in predictions)
        {
            var points = PredictionScoreCalculator.Calculate(prediction, results, session.Type);

            // при пересчёте применяем только разницу с ранее начисленным
            var delta = points - prediction.TotalPointsForThisPrediction;

            prediction.TotalPointsForThisPrediction = points;
            await predictionRepository.UpdateAsync(prediction);
            totalAwarded += points;

            if (delta == 0 || !isCurrentSeason) continue;

            var user = await userRepository.GetByIdAsync(prediction.UserId);
            if (user is null) continue;

            user.Points += delta;
            await userRepository.UpdateAsync(user);

            // в чемпионате учитываются только прогнозы, сделанные после вступления
            var membership = memberships.FirstOrDefault(m => m.UserId == user.Id);
            if (membership is not null && membership.JoinedAt <= prediction.Created)
            {
                membership.TotalPoints += delta;
                await userInChampionshipRepository.UpdateAsync(membership);
            }
        }

        return new ScoringSummaryDto
        {
            SessionId = sessionId,
            PredictionsScored = predictions.Count,
            TotalPointsAwarded = totalAwarded
        };
    }
}