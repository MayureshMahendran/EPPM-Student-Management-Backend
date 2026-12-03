using ERPM_Backend.Data;
using ERPM_Backend.Models;
using ERPM_Backend.Services.Interfaces;
using ERPM_Backend.Common;
using ERPM_Backend.DTOs.Sessions;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace ERPM_Backend.Services
{
    public class SessionService : ISessionService
    {
        private readonly ApplicationDbContext _db;

        public SessionService(ApplicationDbContext db)
        {
            _db = db;
        }

        // Get session (list or single)
        public async Task<ApiResponse<object>> GetAsync(Guid? id)
        {
            var query = _db.Sessions
                .AsNoTracking()
                .Select(s => new SessionGetDto
                {
                    SessionId = s.SessionId,
                    SessionName = s.SessionName
                });

            if (!id.HasValue)
            {
                var allDtos = await query.ToListAsync();
                return ApiResponse<object>.Ok(allDtos);
            }

            var dto = await query.FirstOrDefaultAsync(s => s.SessionId == id.Value);
            if (dto == null)
            {
                return ApiResponse<object>.Fail(new[] { "Not found" }, "Session not found");
            }

            return ApiResponse<object>.Ok(dto);
        }

        // Create session
        public async Task<ApiResponse<SessionDto>> CreateAsync(CreateSessionRequest request)
        {
            var cls = await _db.Classes.FindAsync(request.ClassId);
            if (cls == null) return ApiResponse<SessionDto>.Fail(new[] { "Invalid ClassId" }, "Validation failed");

            var session = new Session
            {
                SessionId = Guid.NewGuid(),
                SessionName = request.SessionName,
                ClassId = request.ClassId
            };

            _db.Sessions.Add(session);
            await _db.SaveChangesAsync();

            var dto = new SessionDto
            {
                SessionId = session.SessionId,
                SessionName = session.SessionName,
                ClassId = session.ClassId,
                ClassName = cls.ClassName,
                CourseId = cls.CourseId,
                CourseName = cls.Course != null ? cls.Course.CourseName : null
            };

            return ApiResponse<SessionDto>.Ok(dto, "Session Created Successfully");
        }

        // Update session
        public async Task<ApiResponse<SessionDto>> UpdateAsync(Guid id, UpdateSessionRequest request)
        {
            var existing = await _db.Sessions.FindAsync(id);
            if (existing == null) return ApiResponse<SessionDto>.Fail(new[] { "Not found" }, "Session not found");

            string? className = null;
            string? courseName = null;
            Guid? courseId = null;

            if (request.ClassId.HasValue)
            {
                var cls = await _db.Classes.FindAsync(request.ClassId.Value);
                if (cls == null) return ApiResponse<SessionDto>.Fail(new[] { "Invalid ClassId" }, "Validation failed");
                existing.ClassId = request.ClassId.Value;
                className = cls.ClassName;
                courseId = cls.CourseId;
                courseName = cls.Course != null ? cls.Course.CourseName : null;
            }
            else
            {
                var cls = await _db.Classes.FindAsync(existing.ClassId);
                className = cls?.ClassName;
                courseId = cls?.CourseId;
                courseName = cls != null && cls.Course != null ? cls.Course.CourseName : null;
            }

            existing.SessionName = request.SessionName;
            await _db.SaveChangesAsync();

            var dto = new SessionDto
            {
                SessionId = existing.SessionId,
                SessionName = existing.SessionName,
                ClassId = existing.ClassId,
                ClassName = className,
                CourseId = courseId,
                CourseName = courseName
            };

            return ApiResponse<SessionDto>.Ok(dto, "Session Updated Successfully");
        }

        // Delete session
        public async Task<ApiResponse<object>> DeleteAsync(Guid id)
        {
            var existing = await _db.Sessions.FindAsync(id);
            if (existing == null) return ApiResponse<object>.Fail(new[] { "Not found" }, "Session not found");
            _db.Sessions.Remove(existing);
            await _db.SaveChangesAsync();
            return ApiResponse<object>.Ok(null, "Session Deleted Successfully");
        }
    }
}
