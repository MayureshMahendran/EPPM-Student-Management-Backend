namespace ERPM_Backend.Models
{
    public class Courses
    {
        public Guid CourseId { get; set; }
        public string CourseName { get; set; } = null!;

        // Navigation: a course has many classes
        public ICollection<Class> Classes { get; set; } = new List<Class>();
    }
}
