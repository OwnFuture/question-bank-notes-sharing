using QuestionBank.Api.Features.Votes;

namespace QuestionBank.Tests.BusinessRules;

/// <summary>
/// BR-09 — SRS 4.1:
/// A = 12 × 3 + 40 = 76
/// B = 20 × 3 + 10 = 70.
/// </summary>
public class PopularityCalculatorTests
{
    [Theory]
    [InlineData(12, 40, 76)]
    [InlineData(20, 10, 70)]
    public void Calculate_ValidInputs_ReturnsExpectedScore(
        int upvotes,
        int downloadsLast30Days,
        int expected)
    {
        // Act
        var result = PopularityCalculator.Calculate(
            upvotes,
            downloadsLast30Days);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Calculate_ZeroInputs_ReturnsZero()
    {
        // Act
        var result = PopularityCalculator.Calculate(0, 0);

        // Assert
        Assert.Equal(0, result);
    }

    [Fact]
    public void Calculate_ZeroUpvotes_ReturnsDownloadCount()
    {
        // Act
        var result = PopularityCalculator.Calculate(0, 40);

        // Assert
        Assert.Equal(40, result);
    }

    [Fact]
    public void Calculate_ZeroDownloads_ReturnsWeightedUpvotes()
    {
        // Act
        var result = PopularityCalculator.Calculate(12, 0);

        // Assert
        Assert.Equal(36, result);
    }

    [Fact]
    public void Calculate_NegativeUpvotes_ThrowsArgumentOutOfRangeException()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => PopularityCalculator.Calculate(-1, 10));
    }

    [Fact]
    public void Calculate_NegativeDownloads_ThrowsArgumentOutOfRangeException()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => PopularityCalculator.Calculate(10, -1));
    }

    [Fact]
    public void Calculate_UpvotesOverflow_ThrowsOverflowException()
    {
        // Act & Assert
        Assert.Throws<OverflowException>(
            () => PopularityCalculator.Calculate(int.MaxValue, 0));
    }

    [Fact]
    public void Calculate_TotalScoreOverflow_ThrowsOverflowException()
    {
        // Act & Assert
        Assert.Throws<OverflowException>(
            () => PopularityCalculator.Calculate(1, int.MaxValue));
    }
}
