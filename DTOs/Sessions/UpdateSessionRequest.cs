using System.ComponentModel.DataAnnotations;

namespace ERPM_Backend.DTOs.Sessions
{
    /// <summary>
    /// DTO for updating an existing session. ClassId is optional; when omitted
    /// the existing ClassId will be preserved.
    /// </summary>
    public class UpdateSessionRequest
    {
        [Required]
        public string SessionName { get; set; } = null!;

        // Optional: if provided, the session will be moved to this ClassId
        public Guid? ClassId { get; set; }
    }
}
