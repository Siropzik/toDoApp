using System.ComponentModel.DataAnnotations;

namespace ToDo.Core.DTOs
{
    /// <summary>
    /// DTO для создания новой задачи
    /// </summary>
    public class CreateTaskDto
    {
        /// <summary>
        /// Название задачи (обязательно, 3-255 символов)
        /// </summary>
        [Required(ErrorMessage = "Название задачи обязательно")]
        [StringLength(255, MinimumLength = 3, ErrorMessage = "Название должно быть от 3 до 255 символов")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Описание задачи (опционально, макс 2000 символов)
        /// </summary>
        [StringLength(2000, ErrorMessage = "Описание не может превышать 2000 символов")]
        public string? Description { get; set; }

        /// <summary>
        /// Дата завершения (опционально)
        /// </summary>
        [DataType(DataType.DateTime)]
        public DateTime? DueDate { get; set; }

        /// <summary>
        /// ID категории (опционально)
        /// </summary>
        [Range(1, int.MaxValue, ErrorMessage = "ID категории должна быть положительным числом")]
        public int? CategoryId { get; set; }
    }
}
