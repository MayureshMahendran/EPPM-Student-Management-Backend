using System;

namespace ERPM_Backend.Models
{
    public class StudentProfile
    {
        // PK and FK to User.Id
        public Guid UserId { get; set; }

        public string StudentId { get; set; } = null!; 
        public string? MedRegNo { get; set; }
        public short? GradYear { get; set; }
        public string? Faculty { get; set; }
        public string? ProfileImageUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public User? User { get; set; }
    }
}
