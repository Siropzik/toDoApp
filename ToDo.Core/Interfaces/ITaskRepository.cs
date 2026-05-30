using ToDo.Core.Entities;

namespace ToDo.Core.Interfaces;

public interface ITaskRepository : IGenericRepository<TaskItem>
{
    Task<(IEnumerable<TaskItem> Tasks, int TotalCount)> GetPagedTasksAsync(
        int userId,
        int pageNumber,
        int pageSize,
        string? searchTerm,
        int? categoryId,
        string? sortBy = null,
        string? sortOrder = null);

    Task<TaskItem?> GetTaskWithCategoryAsync(int taskId, int userId);
}