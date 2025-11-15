namespace PersonDirectory.Application.Common;

public class PagedResult<T>
{
    public int Page { get; set; }
    public int PageSize { get; set; }

    public int TotalCount { get; set; }

    public List<T> Items { get; set; }

    public PagedResult() { }

    public PagedResult(IEnumerable<T> items, int totalCount, int page, int pageSize)
    {
        Items = items.ToList();
        TotalCount = totalCount;
        Page = page;
        PageSize = pageSize;
    }
}