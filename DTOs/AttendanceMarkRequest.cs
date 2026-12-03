using System;
using System.Collections.Generic;
using ERPM_Backend.Models;

namespace ERPM_Backend.DTOs
{
    public class AttendanceMarkBySessionRequest
    {
        public Guid SessionId { get; set; }
        public List<AttendanceMarkEntry> Marks { get; set; } = new List<AttendanceMarkEntry>();
        public Guid? MarkedBy { get; set; }
    }

    public class AttendanceMarkEntry
    {
        public Guid UserId { get; set; }
        public AttendanceStatus Status { get; set; }
    }
}
