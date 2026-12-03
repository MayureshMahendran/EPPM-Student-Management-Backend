using System;

namespace ERPM_Backend.Models
{
    /// <summary>
    /// Represents an individual learning resource (tute) linked to a topic.
    /// </summary>
    public class Tute
    {
        public Guid TuteId { get; set; }

        public Guid TuteTopicId { get; set; }

        public string Name { get; set; } = null!;

        public TuteType Type { get; set; }

        /// <summary>
        /// External links or source references for this tute.
        /// </summary>
        public string? Source { get; set; }

        public TuteTopic? TuteTopic { get; set; }
    }
}
