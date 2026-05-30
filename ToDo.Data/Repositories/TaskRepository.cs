using Microsoft.EntityFrameworkCore;
using ToDo.Core.Entities;
using ToDo.Core.Interfaces;

namespace ToDo.Data.Repositories;

public class TaskRepository : GenericRepository<TaskItem>, ITaskRepository
{
    public TaskRepository(AppDbContext context) : base(context) { }

    public async Task<(IEnumerable<TaskItem> Tasks, int TotalCount)> GetPagedTasksAsync(
        int userId, int pageNumber, int pageSize, string? searchTerm, int? categoryId, string? sortBy = null, string? sortOrder = null)
    {
        var query = _dbSet.Include(t => t.Category).Where(t => t.UserId == userId).AsQueryable();

        // Поиск по названию или описанию
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(t => t.Title.Contains(searchTerm) ||
                                     (t.Description != null && t.Description.Contains(searchTerm)));
        }

        // Фильтр по категории
        if (categoryId.HasValue)
        {
            query = query.Where(t => t.CategoryId == categoryId.Value);
        }

        var totalCount = await query.CountAsync();

        // Применяем динамическую сортировку
        if (!string.IsNullOrWhiteSpace(sortBy))
        {
            var isDescending = string.Equals(sortOrder, "desc", StringComparison.OrdinalIgnoreCase);
            query = sortBy.ToLower() switch
            {
                "duedate" => isDescending ? query.OrderByDescending(t => t.DueDate) : query.OrderBy(t => t.DueDate),
                "title" => isDescending ? query.OrderByDescending(t => t.Title) : query.OrderBy(t => t.Title),
                _ => isDescending ? query.OrderByDescending(t => t.CreatedAt) : query.OrderBy(t => t.CreatedAt)
            };
        }
        else
        {
            query = query.OrderByDescending(t => t.CreatedAt);
        }

        // Пагинация выполняется строго на стороне БД
        var tasks = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (tasks, totalCount);
    }

    public async Task<TaskItem?> GetTaskWithCategoryAsync(int taskId, int userId)
    {
        return await _dbSet
            .Include(t => t.Category)
            .FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId);
    }
}