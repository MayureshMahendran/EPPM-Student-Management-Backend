using ERPM_Backend.Common;
using ERPM_Backend.Models;
using ERPM_Backend.DTOs;
using System;
using System.Threading.Tasks;

namespace ERPM_Backend.Services.Interfaces
{
    public interface IAttendanceService
    {
        Task<ApiResponse<object>> GetAsync(Guid? id = null,
            Guid? userId = null,
            Guid? sessionId = null,
            int pageNumber = 1,
            int pageSize = 10,
            string? search = null,
            string? sortBy = null,
            string? sortDir = null,
            AttendanceStatus? status = null,
            DateTime? startDate = null,
            DateTime? endDate = null);

        Task<ApiResponse<object>> MarkBySessionAsync(AttendanceMarkBySessionRequest request, Guid? markedBy = null);

        Task<ApiResponse<object>> MarkByStudentAsync(AttendanceMarkByStudentRequest request, Guid? markedBy = null);
    }
}
