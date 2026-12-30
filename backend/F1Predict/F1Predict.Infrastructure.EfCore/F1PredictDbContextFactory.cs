using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace F1Predict.Infrastructure.EfCore;

/// <summary>
/// Фабрика для dotnet ef на этапе разработки. Строка подключения — из переменной
/// окружения или локальный дефолт (совпадает с appsettings.Development.json).
/// </summary>
public class F1PredictDbContextFactory : IDesignTimeDbContextFactory<F1PredictDbContext>
{
    public F1PredictDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__Default")
            ?? "Host=localhost;Port=5433;Database=f1predict;Username=f1;Password=f1pass";

        var options = new DbContextOptionsBuilder<F1PredictDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new F1PredictDbContext(options);
    }
}