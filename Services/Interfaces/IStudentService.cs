using System;
using System.Threading.Tasks;
using ERPM_Backend.Common;
using ERPM_Backend.DTOs.Students;
using ERPM_Backend.DTOs;

namespace ERPM_Backend.Services.Interfaces
{
    public interface IStudentService
    {
        // Get students 
        Task<ApiResponse<PagedResponse<StudentDetailsDto>>> GetStudentsAsync(Guid? id, int pageNumber, int pageSize, string? search, string? sortBy, string? sortDirection, string? status, string? faculty, string? studentNumber, string? email);

        // Register a new student
        Task<ApiResponse<object>> StudentRegisterAsync(RegisterRequest request);

        // Update student details
        Task<ApiResponse<StudentDetailsDto>> UpdateStudentAsync(Guid id, StudentUpdateRequest request);

        // Delete a student
        Task<ApiResponse<object>> DeleteStudentAsync(Guid id);

        // Soft delete a student
        Task<ApiResponse<object>> SoftDeleteStudentAsync(Guid id);

        // Autocomplete search leveraging StudentId & (FirstName, LastName) indexes
        Task<ApiResponse<PagedResponse<StudentAutocompleteDto>>> GetStudentAutocompleteAsync(
            string? query,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default);
    }
}
