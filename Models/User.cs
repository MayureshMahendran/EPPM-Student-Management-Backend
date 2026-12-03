using System;
using Microsoft.AspNetCore.Identity;

namespace ERPM_Backend.Models
{
    public class User : IdentityUser<Guid>
    {
        // Use the Id provided by IdentityUser<Guid> (do not hide with 'new')
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        // Roles are managed via ASP.NET Identity (many-to-many). Remove single Role property to allow multiple roles per user.
        public UserStatus Status { get; set; } = UserStatus.Active;
        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    }
}
