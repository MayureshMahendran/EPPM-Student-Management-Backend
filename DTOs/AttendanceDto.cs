using System;
using ERPM_Backend.Models;

namespace ERPM_Backend.DTOs
{
    public class AttendanceDto
    {
        public Guid AttendanceId { get; set; }
        public Guid UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public Guid SessionId { get; set; }
        public string? SessionName { get; set; }
        public AttendanceStatus Status { get; set; }
        public DateTime MarkedAt { get; set; }
        public Guid MarkedBy { get; set; }
        public string? MarkedByName { get; set; }
    }
}
