namespace Infrastructure.Pagination;

// PageIndex is zero-based.
public record PaginationRequest(int PageIndex = 0, int PageSize = PaginationRequest.DefaultPageSize)
{
    public const int DefaultPageSize = 10;

    public const int MaxPageSize = 100;

    public bool IsValid => PageIndex >= 0 && PageSize is > 0 and <= MaxPageSize;
}
