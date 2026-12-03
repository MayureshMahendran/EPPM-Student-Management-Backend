using ERPM_Backend.Models;
using ERPM_Backend.Services.Interfaces;
using ERPM_Backend.DTOs.Sessions;
using ERPM_Backend.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERPM_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SessionsController : ControllerBase
    {
        private readonly ISessionService _service;

        public SessionsController(ISessionService service)
        {
            _service = service;
        }

        // Get all sessions or a specific session by ID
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

        // Create a new session
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CreateSessionRequest request)
        {
            var created = await _service.CreateAsync(request);
            if (!created.Success) return BadRequest(created);
            return CreatedAtAction(nameof(Get), new { id = created.Data?.SessionId }, created);
        }

        // Update an existing session
        [HttpPut]
        public async Task<IActionResult> Update([FromQuery] Guid id, [FromBody] UpdateSessionRequest request)
        {
            var resp = await _service.UpdateAsync(id, request);
            if (!resp.Success)
            {
                if (resp.Errors?.Contains("Not found") == true) return NotFound(resp);
                return BadRequest(resp);
            }
            return Ok(resp);
        }

        // Delete a session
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
