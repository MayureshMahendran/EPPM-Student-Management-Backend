using ERPM_Backend.DTOs.Sessions;
using System.Collections.Generic;

namespace ERPM_Backend.DTOs.Classes
{
    /// <summary>
    /// DTO used for GET responses for a class. Contains sessions without repeating course data.
    /// </summary>
    public class ClassGetDto
    {
        public Guid ClassId { get; set; }
        public string ClassName { get; set; } = null!;

        // Sessions with minimal data (no course or class duplication)
        public List<SessionGetDto> Sessions { get; set; } = new List<SessionGetDto>();
    }
}
