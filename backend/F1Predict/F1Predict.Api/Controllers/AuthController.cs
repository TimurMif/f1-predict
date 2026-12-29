using System.Text.Json;
using F1Predict.Api.Authentication;
using F1Predict.Contracts.Dto;
using F1Predict.Contracts.ServiceInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace F1Predict.Api.Controllers;

/// <summary>
/// Вход через VK и Telegram, привязка второго способа входа, тестовый вход для разработки
/// </summary>
[ApiController]
[Route("api/auth")]
[Authorize]
public class AuthController(
    IAuthService authService,
    IUserService userService,
    TelegramAuthVerifier telegramVerifier,
    VkAuthClient vkClient,
    JwtTokenService jwtTokenService,
    IOptions<AuthOptions> authOptions,
    IWebHostEnvironment environment,
    TimeProvider timeProvider) : ControllerBase
{
    /// <summary>
    /// Вход через Telegram: тело запроса — объект, который вернул виджет Telegram.
    /// </summary>
    [AllowAnonymous]
    [HttpPost("telegram")]
    public async Task<ActionResult<AuthResultDto>> LoginWithTelegram(
        [FromBody] Dictionary<string, JsonElement> data)
        => Ok(await SignInAsync(telegramVerifier.Verify(data)));

    /// <summary>
    /// Вход через VK ID: код, device_id, code_verifier и state, полученные фронтендом.
    /// </summary>
    [AllowAnonymous]
    [HttpPost("vk")]
    public async Task<ActionResult<AuthResultDto>> LoginWithVk(
        [FromBody] VkLoginDto dto, CancellationToken cancellationToken)
        => Ok(await SignInAsync(await vkClient.ExchangeCodeAsync(dto, cancellationToken)));

    /// <summary>
    /// Привязать Telegram к текущему профилю.
    /// </summary>
    [Authorize]
    [HttpPost("link/telegram")]
    public async Task<ActionResult<UserDto>> LinkTelegram(
        [FromBody] Dictionary<string, JsonElement> data,
        [CurrentUserId] int currentUserId)
        => Ok(await authService.LinkAsync(currentUserId, telegramVerifier.Verify(data)));

    /// <summary>
    /// Привязать VK к текущему профилю.
    /// </summary>
    [Authorize]
    [HttpPost("link/vk")]
    public async Task<ActionResult<UserDto>> LinkVk(
        [FromBody] VkLoginDto dto,
        [CurrentUserId] int currentUserId,
        CancellationToken cancellationToken)
        => Ok(await authService.LinkAsync(currentUserId, await vkClient.ExchangeCodeAsync(dto, cancellationToken)));

    /// <summary>
    /// Текущий пользователь.
    /// </summary>
    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> Me([CurrentUserId] int currentUserId)
    {
        var user = await userService.GetByIdAsync(currentUserId);
        return user is null ? NotFound() : Ok(user);
    }

    /// <summary>
    /// Только Development: токен для существующего пользователя без провайдера.
    /// </summary>
    [AllowAnonymous]
    [HttpPost("dev-login")]
    public async Task<ActionResult<AuthResultDto>> DevLogin([FromBody] DevLoginDto dto)
    {
        if (!environment.IsDevelopment()) return NotFound();

        var user = await userService.GetByIdAsync(dto.UserId);
        return user is null ? NotFound() : Ok(BuildResult(user, isNewUser: false, dto.AsAdmin));
    }

    /// <summary>
    /// Только Development: данные «как от Telegram» с правильной подписью, чтобы проверить вход.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("dev/telegram-sample")]
    public ActionResult<Dictionary<string, object>> DevTelegramSample(
        [FromQuery] long id,
        [FromQuery] string firstName = "Tester",
        [FromQuery] string? username = null,
        [FromQuery] long? authDate = null)
    {
        if (!environment.IsDevelopment()) return NotFound();

        var date = authDate ?? timeProvider.GetUtcNow().ToUnixTimeSeconds();
        var fields = new Dictionary<string, string>
        {
            ["id"] = id.ToString(),
            ["first_name"] = firstName,
            ["auth_date"] = date.ToString()
        };
        var payload = new Dictionary<string, object>
        {
            ["id"] = id,
            ["first_name"] = firstName,
            ["auth_date"] = date
        };
        if (!string.IsNullOrWhiteSpace(username))
        {
            fields["username"] = username;
            payload["username"] = username;
        }

        payload["hash"] = telegramVerifier.ComputeHash(fields);
        return Ok(payload);
    }

    private async Task<AuthResultDto> SignInAsync(ExternalIdentityDto identity)
    {
        var result = await authService.SignInAsync(identity);
        return BuildResult(result.User, result.IsNewUser, IsAdmin(identity));
    }

    private bool IsAdmin(ExternalIdentityDto identity) =>
        authOptions.Value.Admins.Contains($"{identity.Provider}:{identity.ExternalId}", StringComparer.OrdinalIgnoreCase);

    private AuthResultDto BuildResult(UserDto user, bool isNewUser, bool isAdmin)
    {
        var token = jwtTokenService.CreateToken(user, isAdmin);
        return new AuthResultDto
        {
            AccessToken = token.Token,
            ExpiresAt = token.ExpiresAt,
            User = user,
            IsNewUser = isNewUser,
            IsAdmin = isAdmin
        };
    }
}