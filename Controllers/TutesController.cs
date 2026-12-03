using ERPM_Backend.Models;
using ERPM_Backend.DTOs;
using ERPM_Backend.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ERPM_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TutesController : ControllerBase
    {
        private readonly ITuteService _service;

        public TutesController(ITuteService service)
        {
            _service = service;
        }

        // Get all tutes or a specific tute by id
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

        // Create a new tute
        [HttpPost]
        public async Task<ActionResult> Create(CreateTuteRequest request)
        {
            var created = await _service.CreateAsync(request);
            if (!created.Success) return BadRequest(created);
            return CreatedAtAction(nameof(Get), new { id = created.Data?.TuteId }, created);
        }

        // Update existing tute
        [HttpPut]
        public async Task<IActionResult> Update([FromQuery] Guid id, UpdateTuteRequest request)
        {
            var resp = await _service.UpdateAsync(id, request);
            if (!resp.Success)
            {
                if (resp.Errors?.Contains("Not found") == true) return NotFound(resp);
                return BadRequest(resp);
            }
            return Ok(resp);
        }

        // Delete tute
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
