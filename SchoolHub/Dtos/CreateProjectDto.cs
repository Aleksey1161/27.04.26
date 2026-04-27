using SchoolHub.Models;
using System.ComponentModel.DataAnnotations;

namespace SchoolHub.DTOS
{
    public class CreateProjectDto
    {
        [Required(ErrorMessage = "Введите название проекта")]
        public string Title { get; set; } = string.Empty;
        [Required(ErrorMessage = "Введите описание проекта")]
        public string Description { get; set; } = string.Empty;
        [Required(ErrorMessage = "Введите категорию проекта")]
        public string Category { get; set; } = string.Empty;
        [Required(ErrorMessage = "Введите статус проекта")]
        public string Status { get; set; } = "Идея";
        public DateTime CreatedAt { get; internal set; }
        public User Author { get; internal set; }
    }
}
