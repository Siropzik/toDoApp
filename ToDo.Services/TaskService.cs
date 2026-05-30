using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ToDo.Core.DTOs;
using ToDo.Core.Entities;
using ToDo.Core.Exceptions;
using ToDo.Core.Interfaces;
using ToDo.Data;

namespace ToDo.Services
{
    public class TaskService : ITaskService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;
        private readonly ITaskRepository _taskRepository;

        public TaskService(IUnitOfWork unitOfWork, IMapper mapper, AppDbContext context, ITaskRepository taskRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _context = context;
            _taskRepository = taskRepository;
        }

        public async Task<IEnumerable<TaskResponseDto>> GetAllTasksAsync()
        {
            var tasks = await _unitOfWork.Tasks.GetAllAsync();
            return _mapper.Map<IEnumerable<TaskResponseDto>>(tasks);
        }

        /// <summary>
        /// Получить задачи пользователя с пагинацией и фильтрацией
        /// </summary>
        public async Task<PaginatedResult<TaskResponseDto>> GetTasksByUserIdAsync(
            int userId, int pageNumber = 1, int pageSize = 10, string? searchQuery = null, int? categoryId = null, string? sortBy = null, string? sortOrder = null)
        {
            // Валидация параметров пагинации
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize > 100) pageSize = 100; // Макс размер страницы

            // Получаем пагинированные данные из репозитория
            var (tasks, totalCount) = await _taskRepository.GetPagedTasksAsync(
                userId, pageNumber, pageSize, searchQuery, categoryId, sortBy, sortOrder);

            // Маппируем в DTO
            var mappedTasks = _mapper.Map<List<TaskResponseDto>>(tasks);

            // Возвращаем результат в виде PaginatedResult
            return new PaginatedResult<TaskResponseDto>(mappedTasks, pageNumber, pageSize, totalCount);
        }

        public async Task<TaskResponseDto> CreateTaskAsync(CreateTaskDto dto, int userId)
        {
            // ПРОВЕРКА: Существует ли категория и принадлежит ли она пользователю
            if (dto.CategoryId.HasValue)
            {
                var categoryExists = await _context.Categories
                    .AnyAsync(c => c.Id == dto.CategoryId.Value && c.UserId == userId);

                if (!categoryExists)
                {
                    throw new NotFoundException($"Category with ID {dto.CategoryId} was not found or does not belong to you.");
                }
            }

            var taskEntity = _mapper.Map<TaskItem>(dto);
            taskEntity.UserId = userId;

            await _unitOfWork.Tasks.AddAsync(taskEntity);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<TaskResponseDto>(taskEntity);
        }

        public async Task<TaskResponseDto> UpdateTaskAsync(int id, UpdateTaskDto dto, int userId)
        {
            // 1. Ищем задачу, убеждаемся что она принадлежит текущему юзеру
            var tasks = await _unitOfWork.Tasks.FindAsync(t => t.Id == id && t.UserId == userId);
            var task = tasks.FirstOrDefault();

            if (task == null)
            {
                throw new NotFoundException($"Task with ID {id} was not found or does not belong to you.");
            }

            // 2. Если обновляем категорию — проверяем ее валидность
            if (dto.CategoryId.HasValue)
            {
                var categoryExists = await _context.Categories
                    .AnyAsync(c => c.Id == dto.CategoryId.Value && c.UserId == userId);

                if (!categoryExists)
                {
                    throw new NotFoundException($"Category with ID {dto.CategoryId} was not found or does not belong to you.");
                }
            }

            // 3. Копируем новые данные из DTO в существующую сущность
            _mapper.Map(dto, task);

            // 4. Сохраняем изменения
            _unitOfWork.Tasks.Update(task);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<TaskResponseDto>(task);
        }

        public async Task<TaskResponseDto> UpdateTaskTitleAsync(int id, string title, int userId)
        {
            var tasks = await _unitOfWork.Tasks.FindAsync(t => t.Id == id && t.UserId == userId);
            var task = tasks.FirstOrDefault();

            if (task == null)
            {
                throw new NotFoundException($"Task with ID {id} was not found or does not belong to you.");
            }

            task.Title = title;

            _unitOfWork.Tasks.Update(task);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<TaskResponseDto>(task);
        }

        public async Task DeleteTaskAsync(int id, int userId)
        {
            // Ищем задачу
            var tasks = await _unitOfWork.Tasks.FindAsync(t => t.Id == id && t.UserId == userId);
            var task = tasks.FirstOrDefault();

            if (task == null)
            {
                throw new NotFoundException($"Task with ID {id} was not found or does not belong to you.");
            }

            // Удаляем
            _unitOfWork.Tasks.Remove(task);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<TaskStatsDto> GetTaskStatsAsync(int userId)
        {
            var totalCount = await _context.Tasks.CountAsync(t => t.UserId == userId);
            var completedCount = await _context.Tasks.CountAsync(t => t.UserId == userId && t.IsCompleted);
            var pendingCount = totalCount - completedCount;

            return new TaskStatsDto
            {
                TotalCount = totalCount,
                CompletedCount = completedCount,
                PendingCount = pendingCount
            };
        }
    }
}