namespace F1Predict.Domain.Models;

public static class GrandPrixExtensions
{
    /// <summary>
    /// Этап отменён, если у него есть сессии и все они отменены
    /// </summary>
    public static bool IsCancelled(this GrandPrix grandPrix) =>
        grandPrix.Sessions.Count > 0 && grandPrix.Sessions.All(s => s.Status == SessionStatus.Cancelled);
}