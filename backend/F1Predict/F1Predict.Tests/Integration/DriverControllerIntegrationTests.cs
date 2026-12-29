using System.Net;
using System.Net.Http.Json;
using F1Predict.Contracts.Dto;
using FluentAssertions;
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
        // 1. Arrange: Получаем токен администратора
        var loginResponse = await _client.PostAsJsonAsync("/api/auth/dev-login", new { userId = 1, asAdmin = true });
        var authResult = await loginResponse.Content.ReadFromJsonAsync<AuthResultDto>();
        
        _client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", authResult!.AccessToken);

        // 2. Act
        var payload = new DriverEditDto 
        { 
            FirstName = "AdminTest", 
            LastName = "Driver", 
            Number = "99", 
            Nationality = "Testland", 
            Points = 0, 
            ConstructorId = 1 
        };
        var response = await _client.PostAsJsonAsync("/api/drivers", payload);

        // 3. Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var createdDriver = await response.Content.ReadFromJsonAsync<DriverDto>();
        createdDriver.Should().NotBeNull();
        createdDriver!.LastName.Should().Be("Driver");
    }
}