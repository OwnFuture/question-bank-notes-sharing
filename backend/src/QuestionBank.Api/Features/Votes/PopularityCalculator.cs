namespace QuestionBank.Api.Features.Votes;

/// <summary>
/// BR-09: score = upvotes × 3 + downloads in the last 30 days.
/// Keep it pure so it is easy to test.
/// </summary>
public static class PopularityCalculator
{
    public static int Calculate(
        int upvotes,
        int downloadsLast30Days)
    {
        if (upvotes < 0)
            throw new ArgumentOutOfRangeException(nameof(upvotes));

        if (downloadsLast30Days < 0)
            throw new ArgumentOutOfRangeException(nameof(downloadsLast30Days));

        return checked((upvotes * 3) + downloadsLast30Days);
    }
}
