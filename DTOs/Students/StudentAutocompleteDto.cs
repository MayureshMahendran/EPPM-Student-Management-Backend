using System;

namespace ERPM_Backend.DTOs.Students
{
    public class StudentAutocompleteDto
    {
        public Guid UserId { get; set; }
        public string StudentId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? MedRegNo { get; set; }
        public string? Faculty { get; set; }
    }
}