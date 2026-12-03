using ERPM_Backend.Models;
using ERPM_Backend.Common;
using ERPM_Backend.DTOs.Classes;

namespace ERPM_Backend.Services.Interfaces
{
    public interface IClassService
    {
        Task<ApiResponse<object>> GetAsync(Guid? id);
        Task<ApiResponse<ClassDto>> CreateAsync(CreateClassRequest request);
        Task<ApiResponse<ClassDto>> UpdateAsync(Guid id, UpdateClassRequest request);
        Task<ApiResponse<object>> DeleteAsync(Guid id);
    }
}
