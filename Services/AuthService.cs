using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using ERPM_Backend.Common;
using ERPM_Backend.Data;
using ERPM_Backend.DTOs.Auth;
using ERPM_Backend.Models;
// service interfaces are declared in ERPM_Backend.Services
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ERPM_Backend.Services.Interfaces;

namespace ERPM_Backend.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;
        private readonly ApplicationDbContext _db;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthService(UserManager<User> userManager, RoleManager<IdentityRole<Guid>> roleManager, ApplicationDbContext db, IConfiguration config, IHttpContextAccessor httpContextAccessor)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _db = db;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
        }


        // Login 
        public async Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
                return ApiResponse<LoginResponse>.Fail(new[] { "Invalid credentials" }, "Authentication failed");

            var valid = await _userManager.CheckPasswordAsync(user, request.Password);
            if (!valid)
                return ApiResponse<LoginResponse>.Fail(new[] { "Invalid credentials" }, "Authentication failed");

            var roles = await _userManager.GetRolesAsync(user);

            var token = GenerateJwtToken(user, roles);

            var resp = new LoginResponse
            {
                AccessToken = token.token,
                ExpiresAt = token.expiresAt,
                User = new
                {
                    userId = user.Id,
                    email = user.Email,
                    firstName = user.FirstName,
                    lastName = user.LastName,
                    roles = roles
                }
            };

            // Create and persist a refresh token, then set it as an HttpOnly cookie
            var refresh = await CreateAndSaveRefreshTokenAsync(user.Id);
            SetRefreshTokenCookie(refresh.Token, refresh.ExpiresAt);

            return ApiResponse<LoginResponse>.Ok(resp);
        }

        // Logout
        public async Task<ApiResponse<object>> LogoutAsync()
        {
            var ctx = _httpContextAccessor?.HttpContext;
            if (ctx == null)
                return ApiResponse<object>.Fail(new[] { "No HttpContext" }, "Request failed");

            if (ctx.Request.Cookies.TryGetValue("refreshToken", out var cookieToken) && !string.IsNullOrEmpty(cookieToken))
            {
                var existing = await _db.RefreshTokens.FirstOrDefaultAsync(r => r.Token == cookieToken);
                if (existing != null && existing.IsActive)
                {
                    existing.RevokedAt = DateTime.UtcNow;
                    await _db.SaveChangesAsync();
                }
            }

            // delete cookie
            ctx.Response.Cookies.Delete("refreshToken");

            return ApiResponse<object>.Ok(null, "Logged out");
        }

        // Reset password
        public async Task<ApiResponse<object>> ResetPasswordAsync(string email, ResetPassword resetPassword)
        {
            // Validate that newPassword and confirmPassword match
            if (resetPassword.newPassword != resetPassword.confirmPassword)
            {
                return ApiResponse<object>.Fail(new[]
                { "The new password and confirmation password do not match." }, "Reset password failed");
            }

            // 1. Get the expected normalized email using Identity's built-in normalizer
            var normalizedEmail = _userManager.NormalizeEmail(email);

            // 2. Try standard lookup first
            var user = await _userManager.FindByEmailAsync(email);

            // 3. Fallback: If standard lookup fails due to a database mismatch, 
            // find the user by raw email and self-heal their normalized fields.
            if (user == null)
            {
                user = _db.Users.FirstOrDefault(u => u.Email == email);
                if (user != null)
                {
                    // Automatically correct the mismatched database fields on the fly
                    user.NormalizedEmail = normalizedEmail;
                    user.NormalizedUserName = _userManager.NormalizeName(email);
                    await _userManager.UpdateAsync(user);
                }
            }

            if (user == null)
                return ApiResponse<object>.Fail(new[] { "User not found" }, "Reset password failed");

            var result = await _userManager.ChangePasswordAsync(user, resetPassword.currentPassword, resetPassword.newPassword);

            if (!result.Succeeded)
                return ApiResponse<object>.Fail(result.Errors.Select(e => e.Description), "Reset password failed");

            return ApiResponse<object>.Ok(null, "Password reset successfully");
        }

        // Refresh token endpoint
        public async Task<ApiResponse<LoginResponse>> RefreshTokenAsync()
        {
            var ctx = _httpContextAccessor?.HttpContext;
            if (ctx == null)
                return ApiResponse<LoginResponse>.Fail(new[] { "No HttpContext" }, "Request failed");

            if (!ctx.Request.Cookies.TryGetValue("refreshToken", out var cookieToken) || string.IsNullOrEmpty(cookieToken))
                return ApiResponse<LoginResponse>.Fail(new[] { "No refresh token" }, "Authentication failed");

            var existing = await _db.RefreshTokens.Include(r => r.User).FirstOrDefaultAsync(r => r.Token == cookieToken);
            if (existing == null || !existing.IsActive)
                return ApiResponse<LoginResponse>.Fail(new[] { "Invalid refresh token" }, "Authentication failed");

            var user = existing.User;
            if (user == null)
                return ApiResponse<LoginResponse>.Fail(new[] { "User not found" }, "Authentication failed");

            var roles = await _userManager.GetRolesAsync(user);

            // Revoke old refresh token (rotation)
            existing.RevokedAt = DateTime.UtcNow;

            // create new refresh token and set cookie
            var newRefresh = await CreateAndSaveRefreshTokenAsync(user.Id);
            SetRefreshTokenCookie(newRefresh.Token, newRefresh.ExpiresAt);

            await _db.SaveChangesAsync();

            var access = GenerateJwtToken(user, roles);

            var resp = new LoginResponse
            {
                AccessToken = access.token,
                ExpiresAt = access.expiresAt,
                User = new
                {
                    userId = user.Id,
                    email = user.Email,
                    firstName = user.FirstName,
                    lastName = user.LastName,
                    roles = roles
                }
            };

            return ApiResponse<LoginResponse>.Ok(resp);
        }


        // Generate JWT token
        private (string token, DateTime expiresAt) GenerateJwtToken(User user, IEnumerable<string> roles)
        {
            var key = _config["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key not configured");
            var issuer = _config["Jwt:Issuer"];
            var audience = _config["Jwt:Audience"];

            var keyBytes = Encoding.UTF8.GetBytes(key);
            var creds = new SigningCredentials(new SymmetricSecurityKey(keyBytes), SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
            };

            var claimsIdentity = new ClaimsIdentity(claims);
            if (roles != null)
            {
                foreach (var r in roles)
                {
                    if (!string.IsNullOrEmpty(r))
                        claimsIdentity.AddClaim(new Claim(ClaimTypes.Role, r));
                }
            }

            // Access token lifetime: 1 hour
            var expires = DateTime.UtcNow.AddHours(1);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claimsIdentity.Claims,
                expires: expires,
                signingCredentials: creds
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
            return (tokenString, expires);
        }

        // Create and save a refresh token in the database
        private async Task<RefreshToken> CreateAndSaveRefreshTokenAsync(Guid userId)
        {
            // generate 64 random bytes and encode as base64
            var bytes = new byte[64];
            using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }

            var token = Convert.ToBase64String(bytes);
            var refresh = new RefreshToken
            {
                Token = token,
                UserId = userId,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                CreatedAt = DateTime.UtcNow
            };

            _db.RefreshTokens.Add(refresh);
            await _db.SaveChangesAsync();
            return refresh;
        }

        // Set the refresh token as an HttpOnly cookie
        private void SetRefreshTokenCookie(string token, DateTime expiresAt)
        {
            var options = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = expiresAt,
                Path = "/"
            };

            _httpContextAccessor?.HttpContext?.Response.Cookies.Append("refreshToken", token, options);
        }

    }
}
