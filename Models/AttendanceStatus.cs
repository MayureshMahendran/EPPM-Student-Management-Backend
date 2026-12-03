using System.Text.Json.Serialization;

namespace ERPM_Backend.Models
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum AttendanceStatus
    {
        Absent,
        Present,
    }
}
