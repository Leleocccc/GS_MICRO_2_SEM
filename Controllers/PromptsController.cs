using Microsoft.AspNetCore.Mvc;
using GS_Micro.Data;
using GS_Micro.Models;

namespace GS_Micro.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PromptsController : ControllerBase
    {
        private readonly PromptRepository _repository;

        public PromptsController(PromptRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var prompts = _repository.GetAll();
            return Ok(prompts);
        }
    }
}
