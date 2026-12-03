using ERPM_Backend.Models;
using ERPM_Backend.Services.Interfaces;
using ERPM_Backend.DTOs.Classes;
using ERPM_Backend.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERPM_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClassesController : ControllerBase
    {
        private readonly IClassService _service;

        public ClassesController(IClassService service)
        {
            _service = service;
        }


        // Get all classes or a specific class by ID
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

        // Create a new class
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CreateClassRequest request)
        {
            var created = await _service.CreateAsync(request);
            if (!created.Success) return BadRequest(created);
            return CreatedAtAction(nameof(Get), new { id = created.Data?.ClassId }, created);
        }

        // Update a class
        [HttpPut]
        public async Task<IActionResult> Update([FromQuery] Guid id, [FromBody] UpdateClassRequest request)
        {
            var resp = await _service.UpdateAsync(id, request);
            if (!resp.Success)
            {
                if (resp.Errors?.Contains("Not found") == true) return NotFound(resp);
                return BadRequest(resp);
            }
            return Ok(resp);
        }

        // Delete a class
        [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery] Guid id)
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
