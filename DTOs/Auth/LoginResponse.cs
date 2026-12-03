using System;

namespace ERPM_Backend.DTOs.Auth
{
    public class LoginResponse
    {
        public string AccessToken { get; set; } = null!;
        public DateTime ExpiresAt { get; set; }
        public object User { get; set; } = null!;
    }
}
