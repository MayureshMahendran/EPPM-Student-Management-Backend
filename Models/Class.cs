namespace ERPM_Backend.Models
{
    public class Class
    {
        public Guid ClassId { get; set; }
        public string ClassName { get; set; } = null!;

        // FK to Course
        public Guid CourseId { get; set; }
        public Courses? Course { get; set; }

        // Navigation: a class has many sessions
        public ICollection<Session> Sessions { get; set; } = new List<Session>();
    }
}
