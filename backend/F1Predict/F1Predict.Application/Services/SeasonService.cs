using F1Predict.Application.Exceptions;
using F1Predict.Application.Interfaces;
using F1Predict.Application.Mapping;
using F1Predict.Contracts.Dto;
using F1Predict.Contracts.ServiceInterfaces;
using F1Predict.Domain.Models;

namespace F1Predict.Application.Services;

/// <summary>
/// Сервис сезонов: состояние календаря, титулы чемпионов и очки нового сезона
/// </summary>
public class SeasonService(
    IRepository<Season> seasonRepository,
    IRepository<GrandPrix> grandPrixRepository,
    IRepository<Session> sessionRepository,
    IRepository<Prediction> predictionRepository,
    IRepository<User> userRepository,
    IRepository<UsersChampionship> usersChampionshipRepository,
    IRepository<UserInChampionship> userInChampionshipRepository,
    IRepository<Title> titleRepository,
    IScoringService scoringService,
    TimeProvider timeProvider) : ISeasonService
{
    /// <summary>
    /// Возвращает все сезоны по возрастанию года
    /// </summary>
    public async Task<List<SeasonDto>> GetAllAsync()
    {
        var seasons = await seasonRepository.GetAllAsync();
        var grandPrixs = await grandPrixRepository.GetAllAsync();
        var years = seasons.Select(s => s.Year).Union(grandPrixs.Select(g => g.Year)).OrderBy(y => y);

        var result = new List<SeasonDto>();
        foreach (var year in years)
            result.Add(await BuildDtoAsync(year, seasons.FirstOrDefault(s => s.Year == year)));

        return result;
    }

    /// <summary>
    /// Возвращает сезон по году
    /// </summary>
    public async Task<SeasonDto?> GetByYearAsync(int year)
    {
        var season = await FindSeasonAsync(year);
        var hasGrandPrix = (await grandPrixRepository.GetAllAsync()).Any(g => g.Year == year);
        if (season is null && !hasGrandPrix) return null;

        return await BuildDtoAsync(year, season);
    }

    /// <summary>
    /// Отмечает, что календарь сезона внесён полностью (или снимает отметку)
    /// </summary>
    public async Task<SeasonDto> SetCalendarCompleteAsync(int year, SeasonEditDto dto)
    {
        if (!(await grandPrixRepository.GetAllAsync()).Any(g => g.Year == year))
            throw new NotFoundException($"В сезоне {year} нет этапов");

        var season = await FindSeasonAsync(year);
        if (season is null)
        {
            season = await seasonRepository.AddAsync(new Season { Year = year, IsCalendarComplete = dto.IsCalendarComplete });
        }
        else
        {
            if (season.TitlesAwardedAt is not null && !dto.IsCalendarComplete)
                throw new ConflictException("Титулы за сезон уже выданы — вернуть календарь в редактирование нельзя");

            season.IsCalendarComplete = dto.IsCalendarComplete;
            await seasonRepository.UpdateAsync(season);
        }

        return await BuildDtoAsync(year, season);
    }

    /// <summary>
    /// Выдаёт титулы победителям локальных чемпионатов за завершённый сезон
    /// </summary>
    public async Task<List<TitleDto>> AwardTitlesAsync(int year)
    {
        if (!(await grandPrixRepository.GetAllAsync()).Any(g => g.Year == year))
            throw new NotFoundException($"Сезон {year} не найден");

        var season = await FindSeasonAsync(year);
        if (season is null || !season.IsCalendarComplete)
            throw new ConflictException("Сначала отметьте, что календарь сезона внесён полностью");

        if (season.TitlesAwardedAt is not null)
            throw new ConflictException($"Титулы за сезон {year} уже выданы");

        var sessions = await GetSeasonSessionsAsync(year);
        if (sessions.Count == 0 || sessions.Any(s => s.Status is SessionStatus.Scheduled or SessionStatus.InProgress))
            throw new ConflictException($"Сезон {year} ещё не завершён: остались сессии, которые не прошли");

        // очки за все прогнозы сезона должны быть подсчитаны, иначе победитель определится неверно
        var allPredictions = await predictionRepository.GetAllAsync();
        foreach (var session in sessions.Where(s => s.Status == SessionStatus.Completed))
        {
            if (allPredictions.Any(p => p.SessionId == session.Id))
                await scoringService.ScoreSessionAsync(session.Id);
        }

        var seasonPredictions = await GetPredictionsOfSessionsAsync(sessions);
        var championships = await usersChampionshipRepository.GetAllAsync();
        var memberships = await userInChampionshipRepository.GetAllAsync();
        var titles = await titleRepository.GetAllAsync();

        var awarded = new List<TitleDto>();
        foreach (var championship in championships)
        {
            var standings = memberships
                .Where(m => m.ChampionshipId == championship.Id)
                .Select(m => (Membership: m, Points: GetMembershipPoints(seasonPredictions, m)))
                .ToList();
            if (standings.Count == 0) continue;

            var bestPoints = standings.Max(s => s.Points);
            if (bestPoints <= 0) continue;   // никто не набрал очков — титула нет

            foreach (var winner in standings.Where(s => s.Points == bestPoints))
            {
                var userId = winner.Membership.UserId;
                if (titles.Any(t => t.UserId == userId && t.Year == year)) continue;   // уже выдан

                var user = await userRepository.GetByIdAsync(userId);
                if (user is null) continue;

                var title = await titleRepository.AddAsync(new Title { UserId = user.Id, User = user, Year = year });
                awarded.Add(title.ToDto());
            }
        }

        season.TitlesAwardedAt = timeProvider.GetUtcNow().UtcDateTime;
        await seasonRepository.UpdateAsync(season);

        return awarded;
    }

    /// <summary>
    /// Пересчитывает очки текущего сезона: очки считаются по прогнозам сезона,
    /// а в новом году прогнозов ещё нет, поэтому все очки становятся нулевыми
    /// </summary>
    public async Task<SeasonResetSummaryDto> ResetPointsAsync()
    {
        var season = timeProvider.GetUtcNow().Year;
        var sessions = await GetSeasonSessionsAsync(season);
        var seasonPredictions = await GetPredictionsOfSessionsAsync(sessions);

        var usersUpdated = 0;
        foreach (var user in await userRepository.GetAllAsync())
        {
            var points = seasonPredictions
                .Where(p => p.UserId == user.Id)
                .Sum(p => p.TotalPointsForThisPrediction);
            if (user.Points == points) continue;

            user.Points = points;
            await userRepository.UpdateAsync(user);
            usersUpdated++;
        }

        var membershipsUpdated = 0;
        foreach (var membership in await userInChampionshipRepository.GetAllAsync())
        {
            var points = GetMembershipPoints(seasonPredictions, membership);
            if (membership.TotalPoints == points) continue;

            membership.TotalPoints = points;
            await userInChampionshipRepository.UpdateAsync(membership);
            membershipsUpdated++;
        }

        return new SeasonResetSummaryDto
        {
            Season = season,
            UsersUpdated = usersUpdated,
            MembershipsUpdated = membershipsUpdated
        };
    }

    /// <summary>
    /// Очки участника в чемпионате: только за прогнозы, сделанные после вступления
    /// </summary>
    private static int GetMembershipPoints(IEnumerable<Prediction> seasonPredictions, UserInChampionship membership) =>
        seasonPredictions
            .Where(p => p.UserId == membership.UserId && p.Created >= membership.JoinedAt)
            .Sum(p => p.TotalPointsForThisPrediction);

    private async Task<Season?> FindSeasonAsync(int year) =>
        (await seasonRepository.GetAllAsync()).FirstOrDefault(s => s.Year == year);

    private async Task<SeasonDto> BuildDtoAsync(int year, Season? season)
    {
        var sessions = await GetSeasonSessionsAsync(year);
        var isFinished = sessions.Count > 0 &&
                         sessions.All(s => s.Status is SessionStatus.Completed or SessionStatus.Cancelled);

        return new SeasonDto
        {
            Year = year,
            IsCalendarComplete = season?.IsCalendarComplete ?? false,
            IsFinished = isFinished,
            TitlesAwardedAt = season?.TitlesAwardedAt
        };
    }

    private async Task<List<Session>> GetSeasonSessionsAsync(int year)
    {
        var grandPrixIds = (await grandPrixRepository.GetAllAsync())
            .Where(g => g.Year == year)
            .Select(g => g.Id)
            .ToHashSet();

        return (await sessionRepository.GetAllAsync())
            .Where(s => grandPrixIds.Contains(s.GrandPrixId))
            .ToList();
    }

    private async Task<List<Prediction>> GetPredictionsOfSessionsAsync(IEnumerable<Session> sessions)
    {
        var sessionIds = sessions.Select(s => s.Id).ToHashSet();
        return (await predictionRepository.GetAllAsync())
            .Where(p => sessionIds.Contains(p.SessionId))
            .ToList();
    }
}