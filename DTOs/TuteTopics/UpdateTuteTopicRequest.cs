using System.ComponentModel.DataAnnotations;

namespace ERPM_Backend.DTOs.TuteTopics
{
    /// <summary>
    /// DTO for updating an existing tute topic.
    /// </summary>
    public class UpdateTuteTopicRequest
    {
        [Required]
        public string Name { get; set; } = null!;
    }
}
