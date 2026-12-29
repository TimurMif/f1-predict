using System.ComponentModel.DataAnnotations;

namespace F1Predict.Contracts.Dto;

/// <summary>
/// Вход без провайдера для тестов (работает только в Development)
/// </summary>
public record DevLoginDto
{
    [Range(1, int.MaxValue)]
    public int UserId { get; init; }

    public bool AsAdmin { get; init; }
}