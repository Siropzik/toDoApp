namespace ToDo.Core.DTOs
{
    public record TaskResponseDto(
        int Id,
        string Title,
        string? Description,
        bool IsCompleted,
        DateTime? DueDate,
        int? CategoryId,
        string? CategoryName,
        DateTime CreatedAt
    );
}