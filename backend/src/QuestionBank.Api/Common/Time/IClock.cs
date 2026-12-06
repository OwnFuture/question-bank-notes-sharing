namespace QuestionBank.Api.Common.Time;

/// <summary>Inject IClock instead of calling DateTime.UtcNow so tests can control time.</summary>
public interface IClock
{
    DateTime UtcNow { get; }
}

public sealed class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}
