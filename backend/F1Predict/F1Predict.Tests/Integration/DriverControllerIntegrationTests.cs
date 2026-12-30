using System.Net;
using System.Net.Http.Json;
using F1Predict.Contracts.Dto;
using F1Predict.Infrastructure.EfCore;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace F1Predict.Tests.Integration;

public class DriverControllerIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public DriverControllerIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        // CreateClient автоматически использует настройки из ConfigureWebHost выше
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task GetDrivers_WithoutToken_Returns200Ok()
    {
        // Act
        var response = await _client.GetAsync("/api/drivers");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var drivers = await response.Content.ReadFromJsonAsync<List<DriverDto>>();
        drivers.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task CreateDriver_WithoutToken_Returns401Unauthorized()
    {
        // Arrange
        var payload = new DriverEditDto 
        { 
            FirstName = "Test", LastName = "Driver", Number = "99", 
            Nationality = "Testland", Points = 0, ConstructorId = 1 
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/drivers", payload);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CreateDriver_WithRegularUserToken_Returns403Forbidden()
    {
        // 1. Arrange: Получаем токен обычного пользователя (userId = 1, asAdmin = false)
        var loginResponse = await _client.PostAsJsonAsync("/api/auth/dev-login", new { userId = 1, asAdmin = false });
        loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var authResult = await loginResponse.Content.ReadFromJsonAsync<AuthResultDto>();
        authResult.Should().NotBeNull();
        authResult!.IsAdmin.Should().BeFalse();

        _client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", authResult.AccessToken);

        // 2. Act: Пытаемся создать пилота
        var payload = new DriverEditDto 
        { 
            FirstName = "Test", LastName = "Driver", Number = "99", 
            Nationality = "Testland", Points = 0, ConstructorId = 1 
        };
        var response = await _client.PostAsJsonAsync("/api/drivers", payload);

        // 3. Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task CreateDriver_WithAdminToken_Returns201Created()
    {
        var loginResponse = await _client.PostAsJsonAsync("/api/auth/dev-login", new { userId = 1, asAdmin = true });
        var authResult = await loginResponse.Content.ReadFromJsonAsync<AuthResultDto>();
    
        _client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", authResult!.AccessToken);

        var payload = new DriverEditDto 
        { 
            FirstName = "AdminTest", 
            LastName = "Driver", 
            Number = "99", 
            Nationality = "Testland", 
            Points = 0, 
            ConstructorId = 1 
        };

        try
        {
            var response = await _client.PostAsJsonAsync("/api/drivers", payload);
            
            response.StatusCode.Should().Be(HttpStatusCode.Created);
        
            var createdDriver = await response.Content.ReadFromJsonAsync<DriverDto>();
            createdDriver.Should().NotBeNull();
            createdDriver!.LastName.Should().Be("Driver");
            createdDriver.Number.Should().Be("99");
        }
        finally
        {
            await CleanupTestDriverAsync("99");
        }
    }
    
    private async Task CleanupTestDriverAsync(string number)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<F1PredictDbContext>();
        var driver = await db.Drivers.FirstOrDefaultAsync(d => d.Number == number);
        if (driver is not null)
        {
            db.Drivers.Remove(driver);
            await db.SaveChangesAsync();
        }
    }
}