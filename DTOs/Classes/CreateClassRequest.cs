using System.ComponentModel.DataAnnotations;

namespace ERPM_Backend.DTOs.Classes
{
    /// <summary>
    /// DTO for creating a new class.
    /// </summary>
    public class CreateClassRequest
    {
        [Required]
        public string ClassName { get; set; } = null!;

        [Required]
        public Guid CourseId { get; set; }
    }
}
