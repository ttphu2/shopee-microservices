namespace Infrastructure.Pagination;

// One page of items plus Count, the total number of items across all pages.
public record PaginatedResult<TItem>(int PageIndex, int PageSize, long Count, IReadOnlyList<TItem> Data);
