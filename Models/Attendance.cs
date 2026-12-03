using System;

namespace ERPM_Backend.Models
{
    public class Attendance
    {
        public Guid AttendanceId { get; set; }

        // User who the attendance belongs to
        public Guid UserId { get; set; }
        public User? User { get; set; }

        // Session for which attendance was marked
        public Guid SessionId { get; set; }
        public Session? Session { get; set; }

        // Status of attendance
        public AttendanceStatus Status { get; set; }

        // When it was marked
        public DateTime MarkedAt { get; set; }

        // Who marked the attendance (admin or teacher)
        public Guid MarkedBy { get; set; }
        public User? MarkedByUser { get; set; }
    }
}
