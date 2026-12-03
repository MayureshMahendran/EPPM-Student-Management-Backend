using System.ComponentModel.DataAnnotations;

namespace ERPM_Backend.DTOs.Courses
{
    /// <summary>
    /// DTO for creating a new course.
    /// </summary>
    public class CreateCourseRequest
    {
        [Required]
        public string CourseName { get; set; } = null!;

        // Future: add properties for nested creations (e.g., Classes) if needed
    }
}
