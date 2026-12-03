using System.ComponentModel.DataAnnotations;

namespace ERPM_Backend.DTOs.Sessions
{
    /// <summary>
    /// DTO for creating a new session.
    /// </summary>
    public class CreateSessionRequest
    {
        [Required]
        public string SessionName { get; set; } = null!;

        [Required]
        public Guid ClassId { get; set; }
    }
}
