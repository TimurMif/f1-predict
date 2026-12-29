using F1Predict.Context;
using F1Predict.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace F1Predict.Tests.Integration;

/// <summary>
/// Фабрика для создания экземпляра приложения в памяти для интеграционных тестов.
/// </summary>
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Находим регистрацию F1PredictContext и удаляем её, чтобы заменить на контролируемую версию
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(F1PredictContext));
            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            // Для интеграционных тестов делаем контекст Scoped, чтобы каждый тест мог работать со своим состоянием,
            // или оставляем Singleton, но с гарантированным сидом. Для MVP оставим Singleton с сидом, 
            // но в будущем здесь можно подключить тестовую БД (например, EF Core InMemory или Testcontainers).
            services.AddSingleton<F1PredictContext>(_ => DataSeeder.Seed());
        });
    }
}