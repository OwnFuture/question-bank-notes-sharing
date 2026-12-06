namespace QuestionBank.Api.Common.Paging;

public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int Total);

public static class Paging
{
    public static (int Page, int PageSize) Normalize(int page, int pageSize, int max = 100) =>
        (Math.Max(1, page), Math.Clamp(pageSize, 1, max));
}
