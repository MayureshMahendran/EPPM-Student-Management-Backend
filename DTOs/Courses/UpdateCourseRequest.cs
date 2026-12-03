using System.ComponentModel.DataAnnotations;

namespace ERPM_Backend.DTOs.Courses
{
    /// <summary>
    /// DTO for updating an existing course.
    /// </summary>
    public class UpdateCourseRequest
    {
        [Required]
        public string CourseName { get; set; } = null!;

        // Note: CourseId is supplied via route/query in controllers to follow existing patterns
    }
}
