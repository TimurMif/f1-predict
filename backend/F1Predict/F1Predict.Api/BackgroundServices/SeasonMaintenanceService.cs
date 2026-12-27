using F1Predict.Application.Exceptions;
using F1Predict.Contracts.ServiceInterfaces;

namespace F1Predict.Api.BackgroundServices;

public class SeasonMaintenanceService(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<SeasonMaintenanceService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // для проверок можно поставить 1 в appsettings.Development.json: "SeasonMaintenance": { "IntervalMinutes": 1 }
        var minutes = Math.Max(1, configuration.GetValue("SeasonMaintenance:IntervalMinutes", 60));

        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(minutes));
        do
        {
            await RunOnceAsync();
        } while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task RunOnceAsync()
    {
        try
        {
            using var scope = scopeFactory.CreateScope();
            var seasonService = scope.ServiceProvider.GetRequiredService<ISeasonService>();

            // титулы: сезон завершён, календарь отмечен как полный, титулы ещё не выданы
            var seasons = await seasonService.GetAllAsync();
            foreach (var season in seasons.Where(s => s.IsCalendarComplete && s.IsFinished && s.TitlesAwardedAt is null))
            {
                try
                {
                    var titles = await seasonService.AwardTitlesAsync(season.Year);
                    logger.LogInformation("Титулы за сезон {Season} выданы: {Count}", season.Year, titles.Count);
                }
                catch (ConflictException ex)
                {
                    logger.LogInformation("Титулы за сезон {Season} пока не выданы: {Message}", season.Year, ex.Message);
                }
            }

            // очки текущего сезона (в первый день нового года обнуляют счётчики)
            var reset = await seasonService.ResetPointsAsync();
            if (reset.UsersUpdated + reset.MembershipsUpdated > 0)
                logger.LogInformation(
                    "Очки сезона {Season} пересчитаны: пользователей {Users}, участников чемпионатов {Members}",
                    reset.Season, reset.UsersUpdated, reset.MembershipsUpdated);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при обслуживании сезона");
        }
    }
}