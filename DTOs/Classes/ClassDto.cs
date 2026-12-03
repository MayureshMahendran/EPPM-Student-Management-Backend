using ERPM_Backend.DTOs.Sessions;
using System.Collections.Generic;

namespace ERPM_Backend.DTOs.Classes
{
    public class ClassDto
    {
        public Guid ClassId { get; set; }
        public string ClassName { get; set; } = null!;
        public Guid CourseId { get; set; }
        public string? CourseName { get; set; }
        public List<SessionDto> Sessions { get; set; } = new List<SessionDto>();
    }
}
