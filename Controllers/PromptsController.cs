using Microsoft.AspNetCore.Mvc;
using GS_Micro.Models;
using GS_Micro.Services;

namespace GS_Micro.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PromptsController : ControllerBase
    {
        private readonly PromptService _service;

        public PromptsController(PromptService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Get() => Ok(_service.GetAll());

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var prompt = _service.GetById(id);
            if (prompt == null) return NotFound();
            return Ok(prompt);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Prompt prompt)
        {
            _service.Add(prompt);
            return CreatedAtAction(nameof(GetById), new { id = prompt.Id }, prompt);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Prompt prompt)
        {
            prompt.Id = id;
            _service.Update(prompt);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _service.Delete(id);
            return NoContent();
        }
    }
}
