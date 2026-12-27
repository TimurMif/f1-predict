using F1Predict.Contracts.Dto;

namespace F1Predict.Contracts.ServiceInterfaces;

/// <summary>
/// Интерфейс сервиса сезонов: состояние календаря, титулы чемпионов и очки нового сезона
/// </summary>
public interface ISeasonService
{
    /// <summary>
    /// Возвращает все сезоны, для которых есть этапы или состояние
    /// </summary>
    public Task<List<SeasonDto>> GetAllAsync();

    /// <summary>
    /// Возвращает сезон по году
    /// </summary>
    public Task<SeasonDto?> GetByYearAsync(int year);

    /// <summary>
    /// Отмечает, что календарь сезона внесён полностью (или снимает отметку)
    /// </summary>
    public Task<SeasonDto> SetCalendarCompleteAsync(int year, SeasonEditDto dto);

    /// <summary>
    /// Выдаёт титулы победителям локальных чемпионатов за завершённый сезон (один раз)
    /// </summary>
    public Task<List<TitleDto>> AwardTitlesAsync(int year);

    /// <summary>
    /// Пересчитывает очки пользователей и участников чемпионатов за текущий сезон.
    /// В первый день нового сезона это обнуляет счётчики
    /// </summary>
    public Task<SeasonResetSummaryDto> ResetPointsAsync();
}