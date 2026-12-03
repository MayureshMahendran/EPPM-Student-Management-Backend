using ERPM_Backend.Models;
using ERPM_Backend.DTOs;
using ERPM_Backend.DTOs.Courses;
using ERPM_Backend.Common;

namespace ERPM_Backend.Services.Interfaces
{
    public interface ICourseService
    {
        Task<ApiResponse<object>> GetAsync(Guid? id);
        Task<ApiResponse<CourseDto>> CreateAsync(CreateCourseRequest request);
        Task<ApiResponse<CourseDto>> UpdateAsync(Guid id, UpdateCourseRequest request);
        Task<ApiResponse<object>> DeleteAsync(Guid id);
    }
}
