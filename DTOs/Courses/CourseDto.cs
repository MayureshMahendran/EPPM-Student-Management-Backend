using ERPM_Backend.DTOs.Classes;
using System.Collections.Generic;

namespace ERPM_Backend.DTOs.Courses
{
    public class CourseDto
    {
        public Guid CourseId { get; set; }
        public string CourseName { get; set; } = null!;
        public List<ClassDto> Classes { get; set; } = new List<ClassDto>();
    }
}
