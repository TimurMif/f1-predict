using F1Predict.Domain.Models;

namespace F1Predict.Contracts.Dto;

/// <summary>
/// Личность, подтверждённая внешним провайдером (VK или Telegram)
/// </summary>
public record ExternalIdentityDto
{
    public AuthProvider Provider { get; init; }
    public required string ExternalId { get; init; }
    public required string DisplayName { get; init; }
}