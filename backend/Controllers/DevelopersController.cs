using Backend.Models;
using Backend.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DevelopersController : ControllerBase
    {
        private readonly IRepository<Developer> _repository;

        public DevelopersController(IRepository<Developer> repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Developer>>> GetAll()
        {
            var developers = await _repository.GetAllAsync();
            return Ok(developers);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Developer>> GetById(string id)
        {
            var developer = await _repository.GetByIdAsync(id);
            if (developer == null) return NotFound();
            return Ok(developer);
        }

        [HttpPost]
        public async Task<ActionResult<Developer>> Create(Developer developer)
        {
            developer.CurrentTicketId = null; // Al crearlo, no tiene ticket asignado inicialmente
            await _repository.CreateAsync(developer);
            return CreatedAtAction(nameof(GetById), new { id = developer.Id }, developer);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, Developer developer)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return NotFound();

            // Mantener el ticket activo si no se envía o respetar el actual
            developer.CurrentTicketId = existing.CurrentTicketId;

            await _repository.UpdateAsync(id, developer);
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
