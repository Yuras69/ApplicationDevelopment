namespace GradeManager.Core.Models;

/// <summary>One page of a longer list, with the total needed to draw the pager.</summary>
public record PagedResult<T>(IReadOnlyList<T> Items, int TotalCount, int Page, int PageSize)
{
    public int PageCount => Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));
}
