using F1Predict.Domain.Models;

namespace F1Predict.Tests;

/// <summary>
/// Билдеры доменных моделей для тестов: required-свойства заполнены заглушками.
/// </summary>
internal static class TestModels
{
    public static Constructor Constructor(int id = 1) => new()
    {
        Id = id, Name = $"Team {id}", Nationality = "Testland"
    };

    public static Driver Driver(int id) => new()
    {
        Id = id,
        FirstName = "Test",
        LastName = $"Driver{id}",
        Number = id.ToString(),
        Nationality = "Testland",
        ConstructorId = 1,
        Constructor = Constructor()
    };

    public static GrandPrix GrandPrix(int id = 1) => new()
    {
        Id = id, Name = "Test GP", CircuitName = "Test Circuit",
        Country = "Testland", RoundNumber = 1, Year = 2026
    };

    public static Session Session(int id = 1, SessionType type = SessionType.Race) => new()
    {
        Id = id,
        Name = type.ToString(),
        GrandPrixId = 1,
        GrandPrix = GrandPrix(),
        Type = type,
        Status = SessionStatus.Completed
    };

    public static User User(int id = 1, string nickname = "Тестер",
        string? vkId = null, string? telegramId = null) => new()
    {
        Id = id, Nickname = nickname, VkId = vkId, TelegramId = telegramId
    };

    public static DriverResult Result(Session session, int driverId, int position, int? bestLapMs = null) => new()
    {
        SessionId = session.Id,
        Session = session,
        DriverId = driverId,
        Driver = Driver(driverId),
        Position = position,
        BestLapTimeMs = bestLapMs
    };

    public static Prediction Prediction(Session session, int top1, int top2, int top3, int? lapMs = null) => new()
    {
        UserId = 1,
        User = User(),
        SessionId = session.Id,
        Session = session,
        DriverTopOneId = top1,  DriverTopOne = Driver(top1),
        DriverTopTwoId = top2,  DriverTopTwo = Driver(top2),
        DriverTopThreeId = top3, DriverTopThree = Driver(top3),
        BestSessionLapTimeMs = lapMs
    };
}