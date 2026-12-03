using ERPM_Backend.Common;
using ERPM_Backend.DTOs.TuteTopics;
using ERPM_Backend.Models;

namespace ERPM_Backend.Services.Interfaces
{
    public interface ITuteTopicService
    {
        Task<ApiResponse<object>> GetAsync(Guid? id);
        Task<ApiResponse<TuteTopicDto>> CreateAsync(CreateTuteTopicRequest request);
        Task<ApiResponse<TuteTopicDto>> UpdateAsync(Guid id, UpdateTuteTopicRequest request);
        Task<ApiResponse<object>> DeleteAsync(Guid id);
    }
}
