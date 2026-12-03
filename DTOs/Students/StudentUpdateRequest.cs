using System;
using System.ComponentModel.DataAnnotations;

namespace ERPM_Backend.DTOs.Students
{
    public class StudentUpdateRequest
    {
        [Required]
        public string FirstName { get; set; } = null!;

        [Required]
        public string LastName { get; set; } = null!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        public string? PhoneNumber { get; set; }

        public string? Faculty { get; set; }

        public string? MedRegNo { get; set; }

        public short? GradYear { get; set; }

        public string? Status { get; set; }
    }
}
