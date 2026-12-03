using ERPM_Backend.Models;
using ERPM_Backend.Services.Interfaces;
using ERPM_Backend.DTOs.TuteTopics;
using Microsoft.AspNetCore.Mvc;

namespace ERPM_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TuteTopicsController : ControllerBase
    {
        private readonly ITuteTopicService _service;

        public TuteTopicsController(ITuteTopicService service)
        {
            _service = service;
        }

        // Get all topics or a specific topic by id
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

        // Create a new topic
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CreateTuteTopicRequest request)
        {
            var created = await _service.CreateAsync(request);
            if (!created.Success) return BadRequest(created);
            return CreatedAtAction(nameof(Get), new { id = created.Data?.TuteTopicId }, created);
        }

        // Update existing topic
        [HttpPut]
        public async Task<IActionResult> Update([FromQuery] Guid id, [FromBody] UpdateTuteTopicRequest request)
        {
            var resp = await _service.UpdateAsync(id, request);
            if (!resp.Success)
            {
                if (resp.Errors?.Contains("Not found") == true) return NotFound(resp);
                return BadRequest(resp);
            }
            return Ok(resp);
        }

        // Delete topic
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
