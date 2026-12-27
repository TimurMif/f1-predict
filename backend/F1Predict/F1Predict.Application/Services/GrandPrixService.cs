using F1Predict.Application.Exceptions;
using F1Predict.Application.Interfaces;
using F1Predict.Application.Mapping;
using F1Predict.Contracts.Dto;
using F1Predict.Contracts.ServiceInterfaces;
using F1Predict.Domain.Models;

namespace F1Predict.Application.Services;

/// <summary>
/// Сервис для работы с гран при
/// </summary>
public class GrandPrixService(
    IRepository<GrandPrix> grandPrixRepository,
    IRepository<Session> sessionRepository) : IGrandPrixService
{
    /// <summary>
    /// Возвращает гран при по порядку: сезон, затем номер этапа, отменённые в конце сезона
    /// </summary>
    public async Task<List<GrandPrixDto>> GetAllAsync(int? year = null)
    {
        var grandPrixs = await grandPrixRepository.GetAllAsync();
        return grandPrixs
            .Where(g => year is null || g.Year == year)
            .OrderBy(g => g.Year)
            .ThenBy(g => g.IsCancelled())
            .ThenBy(g => g.RoundNumber)
            .Select(g => g.ToDto())
            .ToList();
    }

    /// <summary>
    /// Возвращает гран при по его Id
    /// </summary>
    public async Task<GrandPrixDto?> GetByIdAsync(int id)
    {
        var grandPrix = await grandPrixRepository.GetByIdAsync(id);
        return grandPrix?.ToDto();
    }

    /// <summary>
    /// Создает новое гран при
    /// </summary>
    public async Task<GrandPrixDto> CreateAsync(GrandPrixEditDto dto)
    {
        await EnsureRoundUnique(dto.Year, dto.RoundNumber, excludeId: null);
        var created = await grandPrixRepository.AddAsync(dto.ToEntity());
        return created.ToDto();
    }

    /// <summary>
    /// Обновляет данные существующего гран при
    /// </summary>
    public async Task<bool> UpdateAsync(int id, GrandPrixEditDto dto)
    {
        var grandPrix = await grandPrixRepository.GetByIdAsync(id);
        if (grandPrix is null) return false;

        // отменённый этап в календарь не входит, его номер ни с чем не конфликтует
        if (!grandPrix.IsCancelled())
            await EnsureRoundUnique(dto.Year, dto.RoundNumber, excludeId: id);

        grandPrix.Name = dto.Name;
        grandPrix.CircuitName = dto.CircuitName;
        grandPrix.Country = dto.Country;
        grandPrix.RoundNumber = dto.RoundNumber;
        grandPrix.Year = dto.Year;
        return await grandPrixRepository.UpdateAsync(grandPrix);
    }

    /// <summary>
    /// Удаляет гран при по его Id (нельзя, если в нём есть сессии)
    /// </summary>
    public async Task<bool> DeleteAsync(int id)
    {
        var grandPrix = await grandPrixRepository.GetByIdAsync(id);
        if (grandPrix is null) return false;

        if (grandPrix.Sessions.Count > 0)
            throw new ConflictException("Нельзя удалить этап, в котором есть сессии");

        return await grandPrixRepository.DeleteAsync(id);
    }

    /// <summary>
    /// Отменяет все ещё не прошедшие сессии этапа (завершённые остаются: у них есть результаты)
    /// </summary>
    public async Task<GrandPrixDto?> CancelAsync(int id)
    {
        var grandPrix = await grandPrixRepository.GetByIdAsync(id);
        if (grandPrix is null) return null;

        var sessions = (await sessionRepository.GetAllAsync())
            .Where(s => s.GrandPrixId == id && (s.Status is SessionStatus.Scheduled or SessionStatus.InProgress))
            .ToList();
        if (sessions.Count == 0)
            throw new ConflictException("В этапе нет сессий, которые можно отменить");

        foreach (var session in sessions)
        {
            session.Status = SessionStatus.Cancelled;
            await sessionRepository.UpdateAsync(session);
        }

        return grandPrix.ToDto();
    }

    /// <summary>
    /// Расставляет номера этапов сезона по дате первой сессии
    /// </summary>
    public async Task<List<GrandPrixDto>> RenumberAsync(int year)
    {
        var grandPrixs = (await grandPrixRepository.GetAllAsync()).Where(g => g.Year == year).ToList();
        if (grandPrixs.Count == 0)
            throw new NotFoundException($"В сезоне {year} нет этапов");

        var active = grandPrixs
            .Where(g => !g.IsCancelled())
            .OrderBy(g => g.Sessions.Count == 0)   // этапы без сессий — в конец
            .ThenBy(g => g.Sessions.Count == 0 ? DateTime.MaxValue : g.Sessions.Min(s => s.DateStart))
            .ThenBy(g => g.RoundNumber)
            .ThenBy(g => g.Id)
            .ToList();

        for (var i = 0; i < active.Count; i++)
        {
            active[i].RoundNumber = i + 1;
            await grandPrixRepository.UpdateAsync(active[i]);
        }

        foreach (var cancelled in grandPrixs.Where(g => g.IsCancelled()))
        {
            cancelled.RoundNumber = 0;
            await grandPrixRepository.UpdateAsync(cancelled);
        }

        return grandPrixs
            .OrderBy(g => g.IsCancelled())
            .ThenBy(g => g.RoundNumber)
            .Select(g => g.ToDto())
            .ToList();
    }

    /// <summary>
    /// Номер этапа уникален среди неотменённых этапов сезона
    /// </summary>
    private async Task EnsureRoundUnique(int year, int round, int? excludeId)
    {
        var all = await grandPrixRepository.GetAllAsync();
        if (all.Any(g => g.Year == year && g.RoundNumber == round && g.Id != excludeId && !g.IsCancelled()))
            throw new ConflictException($"Этап №{round} в сезоне {year} уже существует");
    }
}