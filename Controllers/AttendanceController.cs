using ERPM_Backend.Common;
using ERPM_Backend.DTOs;
using ERPM_Backend.Models;
using ERPM_Backend.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ERPM_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService _service;

        public AttendanceController(IAttendanceService service)
        {
            _service = service;
        }

        // GET api/attendance or api/attendance?id=...
        [HttpGet]
        public async Task<ActionResult<ApiResponse<object>>> Get(
            [FromQuery] Guid? id, 
            [FromQuery] Guid? userId, 
            [FromQuery] Guid? sessionId, 
            [FromQuery] int pageNumber = 1, 
            [FromQuery] int pageSize = 10, 
            [FromQuery] string? search = null, 
            [FromQuery] string? sortBy = null, 
            [FromQuery] string? sortDir = null, 
            [FromQuery] AttendanceStatus? status = null,
            DateTime? startDate = null,
            DateTime? endDate = null)
        {
            var res = await _service.GetAsync(id, userId, sessionId, pageNumber, pageSize, search, sortBy, sortDir, status, startDate, endDate);
            return Ok(res);
        }

        // Mark multiple students for a session
        [HttpPost("mark-by-session")]
        public async Task<ActionResult<ApiResponse<object>>> MarkBySession([FromBody] AttendanceMarkBySessionRequest request)
        {
            Guid? markedBy = null;
            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (Guid.TryParse(idClaim, out var gid)) markedBy = gid;

            var res = await _service.MarkBySessionAsync(request, markedBy);
            return Ok(res);
        }

        // Mark multiple sessions for a student
        [HttpPost("mark-by-student")]
        public async Task<ActionResult<ApiResponse<object>>> MarkByStudent([FromBody] AttendanceMarkByStudentRequest request)
        {
            Guid? markedBy = null;
            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (Guid.TryParse(idClaim, out var gid)) markedBy = gid;

            var res = await _service.MarkByStudentAsync(request, markedBy);
            return Ok(res);
        }
    }
}
