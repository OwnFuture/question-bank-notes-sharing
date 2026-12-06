using QuestionBank.Api.Common.Paging;

namespace QuestionBank.Tests.BusinessRules;

/// <summary>A working example so `dotnet test` runs from day one. Delete it once you have real tests.</summary>
public class SampleTests
{
    [Fact]
    public void Paging_clamps_the_page_size()
    {
        var (page, size) = Paging.Normalize(0, 500, max: 100);
        Assert.Equal(1, page);
        Assert.Equal(100, size);
    }
}
