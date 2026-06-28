using Backend.Models;
using Backend.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnalystsController : ControllerBase
    {
        private readonly IRepository<FunctionalAnalyst> _repository;

        public AnalystsController(IRepository<FunctionalAnalyst> repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<FunctionalAnalyst>>> GetAll()
        {
            var analysts = await _repository.GetAllAsync();
            return Ok(analysts);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<FunctionalAnalyst>> GetById(string id)
        {
            var analyst = await _repository.GetByIdAsync(id);
            if (analyst == null) return NotFound();
            return Ok(analyst);
        }

        [HttpPost]
        public async Task<ActionResult<FunctionalAnalyst>> Create(FunctionalAnalyst analyst)
        {
            await _repository.CreateAsync(analyst);
            return CreatedAtAction(nameof(GetById), new { id = analyst.Id }, analyst);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, FunctionalAnalyst analyst)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return NotFound();

            await _repository.UpdateAsync(id, analyst);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return NotFound();

            await _repository.DeleteAsync(id);
            return NoContent();
        }
    }
}
