namespace ERPM_Backend.DTOs.Sessions
{
    public class SessionDto
    {
        public Guid SessionId { get; set; }
        public string SessionName { get; set; } = null!;
        public Guid ClassId { get; set; }
        public string? ClassName { get; set; }
        public Guid? CourseId { get; set; }
        public string? CourseName { get; set; }
    }
}
