using ToDo.Core.DTOs;

namespace ToDo.Core.Interfaces
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskResponseDto>> GetAllTasksAsync();

        /// <summary>
        /// Получить задачи пользователя с пагинацией и фильтрацией
        /// </summary>
        /// <param name="userId">ID пользователя</param>
        /// <param name="pageNumber">Номер страницы (1-based)</param>
        /// <param name="pageSize">Размер страницы</param>
        /// <param name="searchQuery">Поиск по названию или описанию (опционально)</param>
        /// <returns>Пагинированные результаты</returns>
        Task<PaginatedResult<TaskResponseDto>> GetTasksByUserIdAsync(int userId, int pageNumber = 1, int pageSize = 10, string? searchQuery = null, int? categoryId = null, string? sortBy = null, string? sortOrder = null);

        Task<TaskResponseDto> CreateTaskAsync(CreateTaskDto dto, int userId);

        Task<TaskResponseDto> UpdateTaskAsync(int id, UpdateTaskDto dto, int userId);

        Task<TaskResponseDto> UpdateTaskTitleAsync(int id, string title, int userId);

        Task DeleteTaskAsync(int id, int userId);

        Task<TaskStatsDto> GetTaskStatsAsync(int userId);
    }
}