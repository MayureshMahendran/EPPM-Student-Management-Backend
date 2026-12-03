using System.Text.Json.Serialization;

namespace ERPM_Backend.Models
{
    /// <summary>
    /// Enum representing types of tute resources.
    /// Stored as strings in the database.
    /// </summary>

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum TuteType
    {
        PDF,
        Slides,
        Video
    }
}
