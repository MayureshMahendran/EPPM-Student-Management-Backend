using ERPM_Backend.Common;
using ERPM_Backend.Data;
using ERPM_Backend.DTOs;
using ERPM_Backend.DTOs.Tutes;
using ERPM_Backend.Models;
using ERPM_Backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace ERPM_Backend.Services
{
    public class TuteService : ITuteService
    {
        private readonly ApplicationDbContext _db;

        public TuteService(ApplicationDbContext db)
        {
            _db = db;
        }

        // Get all tutes or a specific tute by id
        public async Task<ApiResponse<object>> GetAsync(Guid? id)
        {
            var query = _db.Tutes
                .AsNoTracking()
                .Select(u => new TuteDto
                {
                    TuteId = u.TuteId,
                    TuteTopicId = u.TuteTopicId,
                    Name = u.Name,
                    Type = u.Type,
                    Source = u.Source,
                    TopicName = u.TuteTopic != null ? u.TuteTopic.Name : null
                });

            if (!id.HasValue)
            {
                var all = await query.ToListAsync();
                return ApiResponse<object>.Ok(all);
            }

            var dto = await query.FirstOrDefaultAsync(u => u.TuteId == id.Value);
            if (dto == null) return ApiResponse<object>.Fail(new[] { "Not found" }, "Tute not found");
            return ApiResponse<object>.Ok(dto);
        }

        // Create a new tute
        public async Task<ApiResponse<TuteDto>> CreateAsync(CreateTuteRequest request)
        {
            // Parse type if provided, otherwise default to PDF
            TuteType type = Models.TuteType.PDF;
            if (!string.IsNullOrWhiteSpace(request.Type))
            {
                if (!Enum.TryParse<TuteType>(request.Type, true, out type))
                    return ApiResponse<TuteDto>.Fail(new[] { "Invalid type" }, "Invalid tute type");
            }

            var tute = new Tute
            {
                TuteId = Guid.NewGuid(),
                TuteTopicId = request.TuteTopicId,
                Name = request.Name,
                Type = type,
                Source = request.Source
            };

            _db.Tutes.Add(tute);
            await _db.SaveChangesAsync();

            // Load created DTO including topic name
            var dto = await _db.Tutes
                .AsNoTracking()
                .Where(u => u.TuteId == tute.TuteId)
                .Select(u => new TuteDto
                {
                    TuteId = u.TuteId,
                    TuteTopicId = u.TuteTopicId,
                    Name = u.Name,
                    Type = u.Type,
                    Source = u.Source,
                    TopicName = u.TuteTopic != null ? u.TuteTopic.Name : null
                })
                .FirstOrDefaultAsync();

            return ApiResponse<TuteDto>.Ok(dto!, "Created");
        }

        // Update an existing tute
        public async Task<ApiResponse<TuteDto>> UpdateAsync(Guid id, UpdateTuteRequest request)
        {
            var existing = await _db.Tutes.FindAsync(id);
            if (existing == null) return ApiResponse<TuteDto>.Fail(new[] { "Not found" }, "Tute not found");

            existing.Name = request.Name;
            existing.Source = request.Source;
            existing.TuteTopicId = request.TuteTopicId;

            if (!string.IsNullOrWhiteSpace(request.Type))
            {
                if (!Enum.TryParse<TuteType>(request.Type, true, out var parsed))
                    return ApiResponse<TuteDto>.Fail(new[] { "Invalid type" }, "Invalid tute type");
                existing.Type = parsed;
            }

            await _db.SaveChangesAsync();

            var dto = await _db.Tutes
                .AsNoTracking()
                .Where(u => u.TuteId == existing.TuteId)
                .Select(u => new TuteDto
                {
                    TuteId = u.TuteId,
                    TuteTopicId = u.TuteTopicId,
                    Name = u.Name,
                    Type = u.Type,
                    Source = u.Source,
                    TopicName = u.TuteTopic != null ? u.TuteTopic.Name : null
                })
                .FirstOrDefaultAsync();

            return ApiResponse<TuteDto>.Ok(dto!, "Updated");
        }

        // Delete a tute by id
        public async Task<ApiResponse<object>> DeleteAsync(Guid id)
        {
            var existing = await _db.Tutes.FindAsync(id);
            if (existing == null) return ApiResponse<object>.Fail(new[] { "Not found" }, "Tute not found");
            _db.Tutes.Remove(existing);
            await _db.SaveChangesAsync();
            return ApiResponse<object>.Ok(null, "Deleted");
        }
    }
}
