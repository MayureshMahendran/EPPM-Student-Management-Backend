using ERPM_Backend.Common;
using ERPM_Backend.Data;
using ERPM_Backend.DTOs.TuteTopics;
using ERPM_Backend.Models;
using ERPM_Backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using ERPM_Backend.DTOs.Tutes;

namespace ERPM_Backend.Services
{
    public class TuteTopicService : ITuteTopicService
    {
        private readonly ApplicationDbContext _db;

        public TuteTopicService(ApplicationDbContext db)
        {
            _db = db;
        }

        // Get all topics or a specific topic by id
        public async Task<ApiResponse<object>> GetAsync(Guid? id)
        {
            var query = _db.TuteTopics
                .AsNoTracking()
                .Select(t => new TuteTopicDto
                {
                    TuteTopicId = t.TuteTopicId,
                    Name = t.Name,
                    Tutes = t.Tutes.Select(u => new TuteDto
                    {
                        TuteId = u.TuteId,
                        TuteTopicId = u.TuteTopicId,
                        Name = u.Name,
                        Type = u.Type,
                        Source = u.Source
                    }).ToList()
                });

            if (!id.HasValue)
            {
                var all = await query.ToListAsync();
                return ApiResponse<object>.Ok(all);
            }

            var dto = await query.FirstOrDefaultAsync(t => t.TuteTopicId == id.Value);
            if (dto == null)
                return ApiResponse<object>.Fail(new[] { "Not found" }, "TuteTopic not found");
            return ApiResponse<object>.Ok(dto);
        }

        // Create a new topic
        public async Task<ApiResponse<TuteTopicDto>> CreateAsync(CreateTuteTopicRequest request)
        {
            var topic = new TuteTopic
            {
                TuteTopicId = Guid.NewGuid(),
                Name = request.Name
            };

            _db.TuteTopics.Add(topic);
            await _db.SaveChangesAsync();

            var dto = new TuteTopicDto
            {
                TuteTopicId = topic.TuteTopicId,
                Name = topic.Name,
                Tutes = new List<TuteDto>()
            };

            return ApiResponse<TuteTopicDto>.Ok(dto, "TuteTopic Created Successfully");
        }

        // Update an existing topic
        public async Task<ApiResponse<TuteTopicDto>> UpdateAsync(Guid id, UpdateTuteTopicRequest request)
        {
            var existing = await _db.TuteTopics.FindAsync(id);
            if (existing == null) return ApiResponse<TuteTopicDto>.Fail(new[] { "Not found" }, "TuteTopic not found");

            existing.Name = request.Name;
            await _db.SaveChangesAsync();

            // Load tutes for response
            var dto = await _db.TuteTopics
                .AsNoTracking()
                .Where(t => t.TuteTopicId == existing.TuteTopicId)
                .Select(t => new TuteTopicDto
                {
                    TuteTopicId = t.TuteTopicId,
                    Name = t.Name,
                    Tutes = t.Tutes.Select(u => new TuteDto
                    {
                        TuteId = u.TuteId,
                        TuteTopicId = u.TuteTopicId,
                        Name = u.Name,
                        Type = u.Type,
                        Source = u.Source
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            return ApiResponse<TuteTopicDto>.Ok(dto!, "TuteTopic Updated Successfully");
        }

        // Delete a topic
        public async Task<ApiResponse<object>> DeleteAsync(Guid id)
        {
            var existing = await _db.TuteTopics.FindAsync(id);
            if (existing == null) return ApiResponse<object>.Fail(new[] { "Not found" }, "TuteTopic not found");
            _db.TuteTopics.Remove(existing);
            await _db.SaveChangesAsync();
            return ApiResponse<object>.Ok(null, "TuteTopic Deleted Successfully");
        }
    }
}
