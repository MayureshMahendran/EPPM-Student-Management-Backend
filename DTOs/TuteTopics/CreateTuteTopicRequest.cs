using System.ComponentModel.DataAnnotations;

namespace ERPM_Backend.DTOs.TuteTopics
{
    /// <summary>
    /// DTO for creating a new tute topic.
    /// </summary>
    public class CreateTuteTopicRequest
    {
        [Required]
        public string Name { get; set; } = null!;
    }
}
