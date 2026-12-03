using System.Threading.Tasks;
using ERPM_Backend.Common;
using ERPM_Backend.DTOs.Auth;
using ERPM_Backend.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERPM_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;

        public AuthController(IAuthService auth)
        {
            _auth = auth;
        }

        // Login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var result = await _auth.LoginAsync(request);
            if (!result.Success)
                return Unauthorized(result);

            return Ok(result);
        }

        // Password reset
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromQuery] string email, [FromBody] ResetPassword request)
        {
            var result = await _auth.ResetPasswordAsync(email, request);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        // Logout
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var result = await _auth.LogoutAsync();
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        // Refresh token
        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken()
        {
            var result = await _auth.RefreshTokenAsync();
            if (!result.Success)
                return Unauthorized(result);

            return Ok(result);
        }

    }
}
