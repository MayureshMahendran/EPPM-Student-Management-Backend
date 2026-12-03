using ERPM_Backend.Models;
using System;
using System.Text.Json.Serialization;

namespace ERPM_Backend.DTOs.Tutes
{
    public class TuteDto
    {
        public Guid TuteId { get; set; }
        public Guid TuteTopicId { get; set; }
        public string Name { get; set; } = null!;

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public TuteType Type { get; set; }
        public string? Source { get; set; }
        public string? TopicName { get; set; }
    }
}
