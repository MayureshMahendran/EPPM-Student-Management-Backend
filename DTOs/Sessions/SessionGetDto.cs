namespace ERPM_Backend.DTOs.Sessions
{
    /// <summary>
    /// DTO used for GET responses for a session — minimal to avoid duplicate data.
    /// </summary>
    public class SessionGetDto
    {
        public Guid SessionId { get; set; }
        public string SessionName { get; set; } = null!;
    }
}
