using Backend.Models;
using Backend.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkspacesController : ControllerBase
    {
        private readonly IRepository<Workspace> _repository;

        public WorkspacesController(IRepository<Workspace> repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Workspace>>> GetAll()
        {
            var workspaces = await _repository.GetAllAsync();
            return Ok(workspaces);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Workspace>> GetById(string id)
        {
            var workspace = await _repository.GetByIdAsync(id);
            if (workspace == null) return NotFound();
            return Ok(workspace);
        }

        [HttpPost]
        public async Task<ActionResult<Workspace>> Create(Workspace workspace)
        {
            await _repository.CreateAsync(workspace);
            return CreatedAtAction(nameof(GetById), new { id = workspace.Id }, workspace);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, Workspace workspace)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return NotFound();
            
            await _repository.UpdateAsync(id, workspace);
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
