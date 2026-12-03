using ERPM_Backend.Common;
using ERPM_Backend.Models;
using ERPM_Backend.DTOs;
using ERPM_Backend.DTOs.Tutes;

namespace ERPM_Backend.Services.Interfaces
{
    public interface ITuteService
    {
        Task<ApiResponse<object>> GetAsync(Guid? id);
        Task<ApiResponse<TuteDto>> CreateAsync(CreateTuteRequest request);
        Task<ApiResponse<TuteDto>> UpdateAsync(Guid id, UpdateTuteRequest request);
        Task<ApiResponse<object>> DeleteAsync(Guid id);
    }
}
