namespace F1Predict.Contracts.Dto;

public record SignInResultDto
{
    public required UserDto User { get; init; }
    public bool IsNewUser { get; init; }
}