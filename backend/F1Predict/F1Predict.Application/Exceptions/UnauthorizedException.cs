namespace F1Predict.Application.Exceptions;

/// <summary>
/// Не удалось подтвердить личность пользователя (HTTP 401).
/// </summary>
public class UnauthorizedException(string message) : Exception(message);