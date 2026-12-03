using ERPM_Backend.Data;
using ERPM_Backend.Models;
using ERPM_Backend.Services.Interfaces;
using ERPM_Backend.Common;
using ERPM_Backend.DTOs.Courses;
using ERPM_Backend.DTOs.Classes;
using ERPM_Backend.DTOs.Sessions;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace ERPM_Backend.Services
{
    public class CourseService : ICourseService
    {
        private readonly ApplicationDbContext _db;

        public CourseService(ApplicationDbContext db)
        {
            _db = db;
        }

        // Get course
        public async Task<ApiResponse<object>> GetAsync(Guid? id)
        {
            var query = _db.Courses
                .AsNoTracking()
                .Select(c => new CourseGetDto
                {
                    CourseId = c.CourseId,
                    CourseName = c.CourseName,
                    Classes = c.Classes.Select(cl => new ClassGetDto
                    {
                        ClassId = cl.ClassId,
                        ClassName = cl.ClassName,
                        Sessions = cl.Sessions.Select(s => new SessionGetDto
                        {
                            SessionId = s.SessionId,
                            SessionName = s.SessionName
                        }).ToList()
                    }).ToList()
                });

            if (!id.HasValue)
            {
                var allDtos = await query.ToListAsync();
                return ApiResponse<object>.Ok(allDtos);
            }

            var dto = await query.FirstOrDefaultAsync(c => c.CourseId == id.Value);
            if (dto == null)
            {
                return ApiResponse<object>.Fail(new[] { "Not found" }, "Course not found");
            }

            return ApiResponse<object>.Ok(dto);
        }

        // Create course
        public async Task<ApiResponse<CourseDto>> CreateAsync(CreateCourseRequest request)
        {
            var course = new Courses
            {
                CourseId = Guid.NewGuid(),
                CourseName = request.CourseName
            };

            _db.Courses.Add(course);
            await _db.SaveChangesAsync();

            var dto = new CourseDto
            {
                CourseId = course.CourseId,
                CourseName = course.CourseName
            };

            return ApiResponse<CourseDto>.Ok(dto, "Course Created Successfully");
        }

        // Update course
        public async Task<ApiResponse<CourseDto>> UpdateAsync(Guid id, UpdateCourseRequest request)
        {
            var existing = await _db.Courses.FindAsync(id);
            if (existing == null) return ApiResponse<CourseDto>.Fail(new[] { "Not found" }, "Course not found");

            existing.CourseName = request.CourseName;
            await _db.SaveChangesAsync();

            var dto = new CourseDto
            {
                CourseId = existing.CourseId,
                CourseName = existing.CourseName
            };

            return ApiResponse<CourseDto>.Ok(dto, "Course Updated Successfully");
        }

        // Delete course
        public async Task<ApiResponse<object>> DeleteAsync(Guid id)
        {
            var existing = await _db.Courses.FindAsync(id);
            if (existing == null) return ApiResponse<object>.Fail(new[] { "Not found" }, "Course not found");
            _db.Courses.Remove(existing);
            await _db.SaveChangesAsync();
            return ApiResponse<object>.Ok(null, "Course Deleted Successfully");
        }
    }
}
