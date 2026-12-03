namespace ERPM_Backend.Models
{
    public class Session
    {
        public Guid SessionId { get; set; }
        public string SessionName { get; set; } = null!;

        // FK to Class
        public Guid ClassId { get; set; }
        public Class? Class { get; set; }
    }
}
