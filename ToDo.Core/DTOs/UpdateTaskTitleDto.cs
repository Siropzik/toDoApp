using System.ComponentModel.DataAnnotations;

namespace ToDo.Core.DTOs
{
    public class UpdateTaskTitleDto
    {
        [Required(ErrorMessage = "Название задачи обязательно")]
        [StringLength(255, MinimumLength = 3, ErrorMessage = "Название должно быть от 3 до 255 символов")]
        public string Title { get; set; } = string.Empty;
    }
}
