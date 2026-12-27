using F1Predict.Application.Interfaces;
using F1Predict.Context;
using F1Predict.Domain.Models;

namespace F1Predict.Infrastructure.Repository;

/// <summary>
/// Репозиторий для работы с сезонами
/// </summary>
public class SeasonRepository(F1PredictContext context) : IRepository<Season>
{
    /// <summary>
    /// Возвращаем все сезоны
    /// </summary>
    public Task<List<Season>> GetAllAsync()
    {
        return Task.FromResult(context.Seasons.ToList());
    }

    /// <summary>
    /// Получаем сезон по Id
    /// </summary>
    public Task<Season?> GetByIdAsync(int id)
    {
        return Task.FromResult(context.Seasons.FirstOrDefault(s => s.Id == id));
    }

    /// <summary>
    /// Добавляем новый сезон
    /// </summary>
    public Task<Season> AddAsync(Season entity)
    {
        if (context.Seasons.Any(s => s.Year == entity.Year))
            throw new InvalidOperationException($"Сезон {entity.Year} уже существует");

        entity.Id = context.Seasons.Select(s => s.Id).DefaultIfEmpty(0).Max() + 1;
        context.Seasons.Add(entity);

        return Task.FromResult(entity);
    }

    /// <summary>
    /// Обновляем существующий сезон
    /// </summary>
    public Task<bool> UpdateAsync(Season entity)
    {
        var existing = context.Seasons.FirstOrDefault(s => s.Id == entity.Id);
        if (existing == null) return Task.FromResult(false);

        existing.IsCalendarComplete = entity.IsCalendarComplete;
        existing.TitlesAwardedAt = entity.TitlesAwardedAt;

        return Task.FromResult(true);
    }

    /// <summary>
    /// Удаляем сезон
    /// </summary>
    public Task<bool> DeleteAsync(int id)
    {
        var entity = context.Seasons.FirstOrDefault(s => s.Id == id);
        if (entity == null) return Task.FromResult(false);

        context.Seasons.Remove(entity);
        return Task.FromResult(true);
    }
}