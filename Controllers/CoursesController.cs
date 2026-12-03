using ERPM_Backend.Models;
using ERPM_Backend.Services.Interfaces;
using ERPM_Backend.DTOs.Courses;
using ERPM_Backend.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERPM_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _service;

        public CoursesController(ICourseService service)
        {
            _service = service;
        }

        // Get all courses or a specific course by ID
        [HttpGet]
        public async Task<ActionResult> Get([FromQuery] Guid? id)
        {
            var resp = await _service.GetAsync(id);
            if (!resp.Success)
            {
                if (id != null && resp.Errors?.Contains("Not found") == true) return NotFound(resp);
                return BadRequest(resp);
            }
            return Ok(resp);
        }

        // Create a new course
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CreateCourseRequest request)
        {
            var created = await _service.CreateAsync(request);
            if (!created.Success) return BadRequest(created);
            return CreatedAtAction(nameof(Get), new { id = created.Data?.CourseId }, created);
        }

        // Update an existing course
        [HttpPut]
        public async Task<ActionResult> Update([FromQuery] Guid id, [FromBody] UpdateCourseRequest request)
        {
            var resp = await _service.UpdateAsync(id, request);
            if (!resp.Success)
            {
                if (resp.Errors?.Contains("Not found") == true) return NotFound(resp);
                return BadRequest(resp);
            }
            return Ok(resp);
        }

        // Delete a course
        [HttpDelete]
        public async Task<ActionResult> Delete([FromQuery] Guid id)
        {
            var resp = await _service.DeleteAsync(id);
            if (!resp.Success)
            {
                if (resp.Errors?.Contains("Not found") == true) return NotFound(resp);
                return BadRequest(resp);
            }
            return Ok(resp);
        }
    }
}
