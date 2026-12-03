using ERPM_Backend.Models;
using ERPM_Backend.Common;
using ERPM_Backend.DTOs.Sessions;

namespace ERPM_Backend.Services.Interfaces
{
    public interface ISessionService
    {
        Task<ApiResponse<object>> GetAsync(Guid? id);
        Task<ApiResponse<SessionDto>> CreateAsync(CreateSessionRequest request);
        Task<ApiResponse<SessionDto>> UpdateAsync(Guid id, UpdateSessionRequest request);
        Task<ApiResponse<object>> DeleteAsync(Guid id);
    }
}
