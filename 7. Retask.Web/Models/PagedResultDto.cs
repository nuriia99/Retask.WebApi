namespace Retask.Web.Models;

public sealed record PagedResultDto<T>(List<T> Items, int Page, int PageSize, int TotalCount, int TotalPages);
