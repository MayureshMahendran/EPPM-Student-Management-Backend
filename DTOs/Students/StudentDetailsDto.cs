using System;

namespace ERPM_Backend.DTOs.Students
{
    public class StudentDetailsDto
    {
        public Guid UserId { get; set; }
        public string Email { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string StudentId { get; set; } = null!;
        public string? MedRegNo { get; set; }
        public short? GradYear { get; set; }
        public string? Faculty { get; set; }
        public string Status { get; set; } = null!;
    }
}
