using Microsoft.AspNetCore.Authorization; 
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims; // Для работы с Claims
using ToDo.Core.DTOs;
using ToDo.Core.Interfaces;

namespace ToDo.API.Controllers;

[Authorize] // 1. Весь контроллер теперь доступен только авторизованным
[Route("api/[controller]")]
[ApiController]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    // Вспомогательный метод для получения ID пользователя из токена
    private int GetUserId()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.Parse(userIdClaim ?? "0");
    }

    [HttpGet]
    public async Task<IActionResult> GetTasks(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? searchQuery = null,
        [FromQuery] int? categoryId = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortOrder = null)
    {
        // Получаем ID текущего пользователя из токена JWT
        var userId = GetUserId();

        // Передаём параметры пагинации, фильтрации и сортировки в сервис
        var response = await _taskService.GetTasksByUserIdAsync(userId, pageNumber, pageSize, searchQuery, categoryId, sortBy, sortOrder);

        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> CreateTask([FromBody] CreateTaskDto dto)
    {
        // 3. Используем ID из токена, а не хардкод
        var userId = GetUserId();
        var responseDto = await _taskService.CreateTaskAsync(dto, userId);

        return CreatedAtAction(nameof(GetTasks), new { id = responseDto.Id }, responseDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTask(int id, [FromBody] UpdateTaskDto dto)
    {
        var updatedTask = await _taskService.UpdateTaskAsync(id, dto, GetUserId());
        return Ok(updatedTask);
    }

    [HttpPatch("{id}/title")]
    public async Task<IActionResult> UpdateTaskTitle(int id, [FromBody] UpdateTaskTitleDto dto)
    {
        var updatedTask = await _taskService.UpdateTaskTitleAsync(id, dto.Title, GetUserId());
        return Ok(updatedTask);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTask(int id)
    {
        await _taskService.DeleteTaskAsync(id, GetUserId());
        return NoContent(); // 204 No Content - стандартный ответ при успешном удалении
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetTaskStats()
    {
        var userId = GetUserId();
        var stats = await _taskService.GetTaskStatsAsync(userId);
        return Ok(stats);
    }
}