using F1Predict.Contracts.Dto;

namespace F1Predict.Contracts.ServiceInterfaces;

/// <summary>
/// Интерфейс сервиса подсчёта очков
/// </summary>
public interface IScoringService
{
    /// <summary>
    /// Подсчитывает (или пересчитывает) очки за все прогнозы на завершённую сессию
    /// и обновляет очки пользователей и участников чемпионатов
    /// </summary>
    public Task<ScoringSummaryDto> ScoreSessionAsync(int sessionId);
}