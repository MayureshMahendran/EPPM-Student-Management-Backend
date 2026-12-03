using ERPM_Backend.Data;
using ERPM_Backend.Models;
using ERPM_Backend.Services.Interfaces;
using ERPM_Backend.Common;
using ERPM_Backend.DTOs.Classes;
using ERPM_Backend.DTOs.Sessions;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace ERPM_Backend.Services
{
    public class ClassService : IClassService
    {
        private readonly ApplicationDbContext _db;

        public ClassService(ApplicationDbContext db)
        {
            _db = db;
        }


        // Get Classes (list or single)
        public async Task<ApiResponse<object>> GetAsync(Guid? id)
        {
            var query = _db.Classes
                .AsNoTracking()
                .Select(cl => new ClassGetDto
                {
                    ClassId = cl.ClassId,
                    ClassName = cl.ClassName,
                    Sessions = cl.Sessions.Select(s => new SessionGetDto
                    {
                        SessionId = s.SessionId,
                        SessionName = s.SessionName
                    }).ToList()
                });

            if (!id.HasValue)
            {
                var allDtos = await query.ToListAsync();
                return ApiResponse<object>.Ok(allDtos);
            }

            var dto = await query.FirstOrDefaultAsync(c => c.ClassId == id.Value);
            if (dto == null)
            {
                return ApiResponse<object>.Fail(new[] { "Not found" }, "Class not found");
            }

            return ApiResponse<object>.Ok(dto);
        }

        // Create Class
        public async Task<ApiResponse<ClassDto>> CreateAsync(CreateClassRequest request)
        {
            var course = await _db.Courses.FindAsync(request.CourseId);
            if (course == null) return ApiResponse<ClassDto>.Fail(new[] { "Invalid CourseId" }, "Validation failed");

            var cls = new Class
            {
                ClassId = Guid.NewGuid(),
                ClassName = request.ClassName,
                CourseId = request.CourseId
            };

            _db.Classes.Add(cls);
            await _db.SaveChangesAsync();

            var dto = new ClassDto
            {
                ClassId = cls.ClassId,
                ClassName = cls.ClassName,
                CourseId = cls.CourseId,
                CourseName = course.CourseName
            };

            return ApiResponse<ClassDto>.Ok(dto, "Class Created Successfully");
        }

        // Update Class
        public async Task<ApiResponse<ClassDto>> UpdateAsync(Guid id, UpdateClassRequest request)
        {
            var existing = await _db.Classes.FindAsync(id);
            if (existing == null) return ApiResponse<ClassDto>.Fail(new[] { "Not found" }, "Class not found");

            string? courseName = null;

            if (request.CourseId.HasValue)
            {
                var course = await _db.Courses.FindAsync(request.CourseId.Value);
                if (course == null) return ApiResponse<ClassDto>.Fail(new[] { "Invalid CourseId" }, "Validation failed");
                existing.CourseId = request.CourseId.Value;
                courseName = course.CourseName;
            }
            else
            {
                var course = await _db.Courses.FindAsync(existing.CourseId);
                courseName = course?.CourseName;
            }

            existing.ClassName = request.ClassName;
            await _db.SaveChangesAsync();

            var dto = new ClassDto
            {
                ClassId = existing.ClassId,
                ClassName = existing.ClassName,
                CourseId = existing.CourseId,
                CourseName = courseName
            };

            return ApiResponse<ClassDto>.Ok(dto, "Class Updated Successfully");
        }

        // Delete Class
        public async Task<ApiResponse<object>> DeleteAsync(Guid id)
        {
            var existing = await _db.Classes.FindAsync(id);
            if (existing == null) return ApiResponse<object>.Fail(new[] { "Not found" }, "Class not found");
            _db.Classes.Remove(existing);
            await _db.SaveChangesAsync();
            return ApiResponse<object>.Ok(null, "Class Deleted Successfully");
        }
    }
}
