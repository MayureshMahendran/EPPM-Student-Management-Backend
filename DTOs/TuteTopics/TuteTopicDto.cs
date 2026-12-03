using ERPM_Backend.DTOs.Tutes;
using System;
using System.Collections.Generic;

namespace ERPM_Backend.DTOs.TuteTopics
{
    public class TuteTopicDto
    {
        public Guid TuteTopicId { get; set; }
        public string Name { get; set; } = null!;
        public List<TuteDto> Tutes { get; set; } = new List<TuteDto>();
    }
}
