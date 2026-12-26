using Microsoft.EntityFrameworkCore;

namespace CarRental.Models;

public interface IPaginated
{
    int PageIndex { get; }
    int TotalPages { get; }
}

public class PaginatedList<T> : IPaginated
{
    public List<T> Items { get; }
    public int PageIndex { get; }
    public int TotalPages { get; }
    public int TotalCount { get; }

    private PaginatedList(List<T> items, int totalCount, int pageIndex, int totalPages)
    {
        Items = items;
        TotalCount = totalCount;
        PageIndex = pageIndex;
        TotalPages = totalPages;
    }

    public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> source, int pageIndex, int pageSize)
    {
        var totalCount = await source.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
        pageIndex = Math.Clamp(pageIndex, 1, totalPages);

        var items = await source.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PaginatedList<T>(items, totalCount, pageIndex, totalPages);
    }
}
