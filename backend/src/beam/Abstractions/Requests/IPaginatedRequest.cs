namespace Beam.Abstractions.Requests;

internal interface IPaginatedRequest
{
    public int PageSize { get; set; }
    public int PageIndex { get; set; }
}

internal record PaginatedResponse<T>( ICollection<T> Data, PaginationInfo PaginationInfo);

internal record PaginationInfo(int Page, int PageSize, int TotalPages, int TotalCount);