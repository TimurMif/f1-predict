namespace F1Predict.Contracts.Dto;

public record AuthResultDto
{
    public required string AccessToken { get; init; }
    public DateTime ExpiresAt { get; init; }
    public required UserDto User { get; init; }
    public bool IsNewUser { get; init; }
    public bool IsAdmin { get; init; }
}