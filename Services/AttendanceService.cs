using ERPM_Backend.Common;
using ERPM_Backend.Data;
using ERPM_Backend.DTOs;
using ERPM_Backend.Models;
using ERPM_Backend.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ERPM_Backend.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly ApplicationDbContext _db;

        public AttendanceService(ApplicationDbContext db)
        {
            _db = db;
        }

        // Get attendance records with optional filters, pagination, and sorting
        public async Task<ApiResponse<object>> GetAsync(
            Guid? id = null,
            Guid? userId = null,
            Guid? sessionId = null,
            int pageNumber = 1,
            int pageSize = 10,
            string? search = null,
            string? sortBy = null,
            string? sortDir = null,
            AttendanceStatus? status = null,
            DateTime? startDate = null,
            DateTime? endDate = null)
        {
            // Base projection expression to avoid code repetition and skip redundant Includes
            IQueryable<AttendanceDto> ProjectToDto(IQueryable<Attendance> source) =>
                source.Select(a => new AttendanceDto
                {
                    AttendanceId = a.AttendanceId,
                    UserId = a.UserId,
                    FirstName = a.User != null ? a.User.FirstName : null,
                    LastName = a.User != null ? a.User.LastName : null,
                    SessionId = a.SessionId,
                    SessionName = a.Session != null ? a.Session.SessionName : null,
                    Status = a.Status,
                    MarkedAt = a.MarkedAt,
                    MarkedBy = a.MarkedBy,
                    MarkedByName = a.MarkedByUser != null ? (a.MarkedByUser.FirstName + " " + a.MarkedByUser.LastName).Trim() : null
                });

            // Single item lookup fast path
            if (id.HasValue)
            {
                var single = await ProjectToDto(_db.Attendances.AsNoTracking().Where(a => a.AttendanceId == id.Value))
                    .FirstOrDefaultAsync();

                if (single == null)
                    return ApiResponse<object>.Fail(new[] { "Not found" }, "Attendance not found");

                return ApiResponse<object>.Ok(single);
            }

            var query = _db.Attendances.AsNoTracking();

            // Filtering
            if (userId.HasValue)
                query = query.Where(a => a.UserId == userId.Value);

            if (sessionId.HasValue)
                query = query.Where(a => a.SessionId == sessionId.Value);

            if (status.HasValue)
                query = query.Where(a => a.Status == status.Value);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                query = query.Where(a =>
                    (a.User != null && (a.User.FirstName.Contains(s) || a.User.LastName.Contains(s))) ||
                    (a.Session != null && a.Session.SessionName.Contains(s)));
            }

            // Filter by start date (inclusive)
            if (startDate.HasValue)
            {
                var start = startDate.Value.Date;

                query = query.Where(a => a.MarkedAt >= start);
            }

            // Filter by end date (inclusive)
            if (endDate.HasValue)
            {
                var endExclusive = endDate.Value.Date.AddDays(1);

                query = query.Where(a => a.MarkedAt < endExclusive);
            }

            // Total count should run BEFORE applying sorting logic for performance
            var total = await query.CountAsync();

            // Dynamic Sorting
            bool isAsc = sortDir?.Equals("asc", StringComparison.OrdinalIgnoreCase) == true;

            query = (sortBy?.ToLower()) switch
            {
                "markedat" => isAsc ? query.OrderBy(a => a.MarkedAt) : query.OrderByDescending(a => a.MarkedAt),
                "user" => isAsc
                    ? query.OrderBy(a => a.User!.FirstName).ThenBy(a => a.User!.LastName)
                    : query.OrderByDescending(a => a.User!.FirstName).ThenByDescending(a => a.User!.LastName),
                _ => query.OrderByDescending(a => a.MarkedAt)
            };

            // Pagination & Projection executed directly on database
            var items = await ProjectToDto(query.Skip((pageNumber - 1) * pageSize).Take(pageSize))
                .ToListAsync();

            var paged = new PagedResponse<AttendanceDto>
            {
                Items = items,
                TotalCount = total,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            return ApiResponse<object>.Ok(paged);
        }

        // Mark attendance for a session
        public async Task<ApiResponse<object>> MarkBySessionAsync(AttendanceMarkBySessionRequest request, Guid? markedBy = null)
        {
            if (request?.Marks == null || request.Marks.Count == 0)
                return ApiResponse<object>.Fail(new[] { "No marks provided" }, "Validation failed");

            var sessionExists = await _db.Sessions.AnyAsync(s => s.SessionId == request.SessionId);
            if (!sessionExists)
                return ApiResponse<object>.Fail(new[] { "Session not found" }, "Validation failed");

            var userIds = request.Marks.Select(m => m.UserId).Distinct().ToList();
            var existingUserIds = await _db.Users.Where(u => userIds.Contains(u.Id)).Select(u => u.Id).ToListAsync();
            var missingUsers = userIds.Except(existingUserIds).ToList();
            if (missingUsers.Any())
                return ApiResponse<object>.Fail(new[] { $"Users not found: {string.Join(',', missingUsers)}" }, "Validation failed");

            var markerId = request.MarkedBy ?? markedBy;
            if (!markerId.HasValue || markerId.Value == Guid.Empty)
                return ApiResponse<object>.Fail(new[] { "MarkedBy user must be provided" }, "Validation failed");

            var isAdmin = await _db.Set<IdentityUserRole<Guid>>()
                .AnyAsync(ur => ur.UserId == markerId.Value && _db.Roles.Any(r => r.Id == ur.RoleId && r.Name == "Admin"));

            if (!isAdmin)
                return ApiResponse<object>.Fail(new[] { "MarkedBy user must be an admin" }, "Validation failed");

            var now = DateTime.UtcNow;

            // Fetch all existing attendance records for this session in a single batch query
            var existingAttendances = await _db.Attendances
                .Where(a => a.SessionId == request.SessionId && userIds.Contains(a.UserId))
                .ToDictionaryAsync(a => a.UserId);

            foreach (var m in request.Marks)
            {
                if (!existingAttendances.TryGetValue(m.UserId, out var existing))
                {
                    _db.Attendances.Add(new Attendance
                    {
                        AttendanceId = Guid.NewGuid(),
                        UserId = m.UserId,
                        SessionId = request.SessionId,
                        Status = m.Status,
                        MarkedAt = now,
                        MarkedBy = markerId.Value
                    });
                }
                else if (existing.Status != m.Status)
                {
                    existing.Status = m.Status;
                    existing.MarkedAt = now;
                    existing.MarkedBy = markerId.Value;
                }
            }

            await _db.SaveChangesAsync();
            return ApiResponse<object>.Ok(null, "Attendance marked");
        }

        // Mark attendance for a student across multiple sessions
        public async Task<ApiResponse<object>> MarkByStudentAsync(AttendanceMarkByStudentRequest request, Guid? markedBy = null)
        {
            if (request?.Marks == null || request.Marks.Count == 0)
                return ApiResponse<object>.Fail(new[] { "No marks provided" }, "Validation failed");

            var userExists = await _db.Users.AnyAsync(u => u.Id == request.UserId);
            if (!userExists)
                return ApiResponse<object>.Fail(new[] { "User not found" }, "Validation failed");

            var sessionIds = request.Marks.Select(m => m.SessionId).Distinct().ToList();
            var existingSessionIds = await _db.Sessions.Where(s => sessionIds.Contains(s.SessionId)).Select(s => s.SessionId).ToListAsync();
            var missingSessions = sessionIds.Except(existingSessionIds).ToList();
            if (missingSessions.Any())
                return ApiResponse<object>.Fail(new[] { $"Sessions not found: {string.Join(',', missingSessions)}" }, "Validation failed");

            var markerId = request.MarkedBy ?? markedBy;
            if (!markerId.HasValue || markerId.Value == Guid.Empty)
                return ApiResponse<object>.Fail(new[] { "MarkedBy user must be provided" }, "Validation failed");

            var isAdmin = await _db.Set<IdentityUserRole<Guid>>()
                .AnyAsync(ur => ur.UserId == markerId.Value && _db.Roles.Any(r => r.Id == ur.RoleId && r.Name == "Admin"));

            if (!isAdmin)
                return ApiResponse<object>.Fail(new[] { "MarkedBy user must be an admin" }, "Validation failed");

            var now = DateTime.UtcNow;

            // Fetch existing attendance records for this student across requested sessions in one batch query
            var existingAttendances = await _db.Attendances
                .Where(a => a.UserId == request.UserId && sessionIds.Contains(a.SessionId))
                .ToDictionaryAsync(a => a.SessionId);

            foreach (var m in request.Marks)
            {
                if (!existingAttendances.TryGetValue(m.SessionId, out var existing))
                {
                    _db.Attendances.Add(new Attendance
                    {
                        AttendanceId = Guid.NewGuid(),
                        UserId = request.UserId,
                        SessionId = m.SessionId,
                        Status = m.Status,
                        MarkedAt = now,
                        MarkedBy = markerId.Value
                    });
                }
                else if (existing.Status != m.Status)
                {
                    existing.Status = m.Status;
                    existing.MarkedAt = now;
                    existing.MarkedBy = markerId.Value;
                }
            }

            await _db.SaveChangesAsync();
            return ApiResponse<object>.Ok(null, "Attendance marked");
        }
    }
}