using System.Threading.Tasks;
using ERPM_Backend.Common;
using ERPM_Backend.DTOs.Auth;
using ERPM_Backend.DTOs.Students;

namespace ERPM_Backend.Services.Interfaces
{
    public interface IAuthService
    {
        // Login
        Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request);

        // Logout
        Task<ApiResponse<object>> LogoutAsync();

        // Password reset
        Task<ApiResponse<object>> ResetPasswordAsync(string email, ResetPassword request);

        // Refresh token
        Task<ApiResponse<LoginResponse>> RefreshTokenAsync();
    }
}
