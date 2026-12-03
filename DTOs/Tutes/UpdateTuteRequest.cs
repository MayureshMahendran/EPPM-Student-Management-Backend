using System;

namespace ERPM_Backend.DTOs
{
    public class UpdateTuteRequest
    {
        public Guid TuteTopicId { get; set; }
        public string Name { get; set; } = null!;
        public string? Type { get; set; }
        public string? Source { get; set; }
    }
}
