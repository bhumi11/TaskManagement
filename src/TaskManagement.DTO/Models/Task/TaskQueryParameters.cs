using TaskManagement.DTO.Utility;

namespace TaskManagement.DTO.Models.Task;

// Bound from the query string: ?pageNumber=1&pageSize=2&status=Todo
public class TaskQueryParameters : BaseQueryPagination
{
    public string? Status { get; set; }
}