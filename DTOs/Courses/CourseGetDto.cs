using ERPM_Backend.DTOs.Classes;
using System.Collections.Generic;

namespace ERPM_Backend.DTOs.Courses
{
    /// <summary>
    /// DTO used for GET responses for a course. Contains classes and their sessions,
    /// avoiding duplication of course data in nested objects.
    /// </summary>
    public class CourseGetDto
    {
        public Guid CourseId { get; set; }
        public string CourseName { get; set; } = null!;

        public List<ClassGetDto> Classes { get; set; } = new List<ClassGetDto>();
    }
}
