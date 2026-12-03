using System.ComponentModel.DataAnnotations;

namespace ERPM_Backend.DTOs.Classes
{
    /// <summary>
    /// DTO for updating an existing class. CourseId is optional; when omitted
    /// the existing CourseId will be preserved.
    /// </summary>
    public class UpdateClassRequest
    {
        [Required]
        public string ClassName { get; set; } = null!;

        // Optional: if provided, the class will be moved to this CourseId
        public Guid? CourseId { get; set; }
    }
}
