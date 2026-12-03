using System;
using System.Collections.Generic;

namespace ERPM_Backend.Models
{
    /// <summary>
    /// Represents a topic/category for learning resources (tutes).
    /// </summary>
    public class TuteTopic
    {
        public Guid TuteTopicId { get; set; }

        public string Name { get; set; } = null!;

        public List<Tute> Tutes { get; set; } = new List<Tute>();
    }
}
