using Microsoft.EntityFrameworkCore;

namespace NorthwindIntegral.Helpers;

public interface IPaginated
{
    int PageIndex  { get; }
    int TotalPages { get; }
    int TotalCount { get; }
    bool HasPrevious { get; }
    bool HasNext     { get; }
}

public class PaginatedList<T> : List<T>, IPaginated
{
    public int  PageIndex  { get; }
    public int  TotalPages { get; }
    public int  TotalCount { get; }
    public bool HasPrevious => PageIndex > 1;
    public bool HasNext     => PageIndex < TotalPages;

    private PaginatedList(List<T> items, int count, int pageIndex, int totalPages)
    {
        TotalCount = count;
        PageIndex  = pageIndex;
        TotalPages = totalPages;
        AddRange(items);
    }

    public static async Task<PaginatedList<T>> CreateAsync(
        IOrderedQueryable<T> source, int pageIndex, int pageSize = 5)
    {
        var count      = await source.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(count / (double)pageSize));
        pageIndex      = Math.Clamp(pageIndex, 1, totalPages);

        var items = await source
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PaginatedList<T>(items, count, pageIndex, totalPages);
    }
}
