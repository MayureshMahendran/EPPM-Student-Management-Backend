using System;
using System.Threading.Tasks;
using ERPM_Backend.Common;
using ERPM_Backend.DTOs.Students;
using ERPM_Backend.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERPM_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize(Roles = "Admin")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        // Get students
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] Guid? id, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null, [FromQuery] string? sortBy = null, [FromQuery] string? sortDirection = null, [FromQuery] string? status = null, [FromQuery] string? faculty = null, [FromQuery] string? studentNumber = null, [FromQuery] string? email = null)
        {
            var res = await _studentService.GetStudentsAsync(id, pageNumber, pageSize, search, sortBy, sortDirection, status, faculty, studentNumber, email);
            if (!res.Success)
                return BadRequest(res);

            return Ok(res);
        }

        // Student creation 
        [HttpPost("create")]
        public async Task<IActionResult> StudentRegister([FromBody] RegisterRequest request)
        {
            var result = await _studentService.StudentRegisterAsync(request);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        // Update student
        [HttpPut()]
        public async Task<IActionResult> Update([FromQuery] Guid id, [FromBody] StudentUpdateRequest request)
        {
            var res = await _studentService.UpdateStudentAsync(id, request);
            if (!res.Success)
                return BadRequest(res);

            return Ok(res);
        }

        // Delete student
        [HttpDelete()]
        public async Task<IActionResult> DeleteStudent([FromQuery] Guid id)
        {
            var res = await _studentService.DeleteStudentAsync(id);
            if (!res.Success)
                return BadRequest(res);
            return Ok(res);
        }

        // Soft Delete student
        [HttpDelete("/soft-delete")]
        public async Task<IActionResult> Delete([FromQuery] Guid id)
        {
            var res = await _studentService.SoftDeleteStudentAsync(id);
            if (!res.Success)
                return BadRequest(res);

            return Ok(res);
        }

        // GET: api/Students/autocomplete?query={query}&pageNumber={pageNumber}&pageSize={pageSize}
        [HttpGet("autocomplete")]
        public async Task<IActionResult> Autocomplete(
            [FromQuery] string? query,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var res = await _studentService.GetStudentAutocompleteAsync(query, pageNumber, pageSize, cancellationToken);
            if (!res.Success)
                return BadRequest(res);

            return Ok(res);
        }
    }
}
