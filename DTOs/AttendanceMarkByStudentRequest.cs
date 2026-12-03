using System;
using System.Collections.Generic;
using ERPM_Backend.Models;

namespace ERPM_Backend.DTOs
{
    public class AttendanceMarkByStudentRequest
    {
        public Guid UserId { get; set; }
        public List<AttendanceMarkSessionEntry> Marks { get; set; } = new List<AttendanceMarkSessionEntry>();
        public Guid? MarkedBy { get; set; }
    }

    public class AttendanceMarkSessionEntry
    {
        public Guid SessionId { get; set; }
        public AttendanceStatus Status { get; set; }
    }
}
