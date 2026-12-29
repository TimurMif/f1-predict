using System.ComponentModel.DataAnnotations;

namespace F1Predict.Contracts.Dto;

/// <summary>
/// Данные, которые фронтенд получил от VK ID после входа
/// </summary>
public record VkLoginDto
{
    [Required, StringLength(4000)]
    public required string Code { get; init; }

    [Required, StringLength(200)]
    public required string DeviceId { get; init; }

    /// <summary>
    /// Исходный PKCE code_verifier, из которого фронтенд получил code_challenge
    /// </summary>
    [Required, StringLength(128, MinimumLength = 43)]
    public required string CodeVerifier { get; init; }

    [Required, StringLength(200)]
    public required string State { get; init; }
}