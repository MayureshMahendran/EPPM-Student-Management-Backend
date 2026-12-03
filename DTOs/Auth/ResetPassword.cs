namespace ERPM_Backend.DTOs.Auth
{
    public class ResetPassword
    {
        public string currentPassword { get; set; }
        public string newPassword { get; set; }
        public string confirmPassword { get; set; }
    }
}
