using Backend.Models;
using Backend.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController : ControllerBase
    {
        private readonly IRepository<Ticket> _ticketRepository;
        private readonly IRepository<Developer> _developerRepository;

        public TicketsController(
            IRepository<Ticket> ticketRepository, 
            IRepository<Developer> developerRepository)
        {
            _ticketRepository = ticketRepository;
            _developerRepository = developerRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Ticket>>> GetAll()
        {
            var tickets = await _ticketRepository.GetAllAsync();
            return Ok(tickets);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Ticket>> GetById(string id)
        {
            var ticket = await _ticketRepository.GetByIdAsync(id);
            if (ticket == null) return NotFound();
            return Ok(ticket);
        }

        [HttpPost]
        public async Task<ActionResult<Ticket>> Create(Ticket ticket)
        {
            ticket.CreatedAt = DateTime.UtcNow;
            ticket.UpdatedAt = DateTime.UtcNow;

            await _ticketRepository.CreateAsync(ticket);

            // Si el ticket se crea directamente en estado InProgress y tiene un desarrollador asignado
            if (ticket.Estado == "InProgress" && !string.IsNullOrEmpty(ticket.DeveloperId))
            {
                await SyncDeveloperActiveTicketAsync(ticket.DeveloperId, ticket.Id);
            }

            return CreatedAtAction(nameof(GetById), new { id = ticket.Id }, ticket);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, Ticket ticket)
        {
            var existing = await _ticketRepository.GetByIdAsync(id);
            if (existing == null) return NotFound();

            // Guardar valores anteriores relevantes
            var previousDevId = existing.DeveloperId;
            var previousEstado = existing.Estado;

            ticket.Id = id;
            ticket.CreatedAt = existing.CreatedAt;
            ticket.UpdatedAt = DateTime.UtcNow;

            await _ticketRepository.UpdateAsync(id, ticket);

            // Lógica de sincronización del desarrollador:
            // Caso 1: El ticket pasó a InProgress
            if (ticket.Estado == "InProgress")
            {
                if (!string.IsNullOrEmpty(ticket.DeveloperId))
                {
                    // Limpiar el ticket activo anterior del nuevo desarrollador y asignarle este
                    await SyncDeveloperActiveTicketAsync(ticket.DeveloperId, ticket.Id);
                }

                // Si el desarrollador cambió, debemos limpiar el estado del desarrollador anterior
                if (!string.IsNullOrEmpty(previousDevId) && previousDevId != ticket.DeveloperId)
                {
                    await ClearDeveloperActiveTicketIfMatchAsync(previousDevId, id);
                }
            }
            // Caso 2: El ticket estaba en InProgress pero ya no lo está (se movió a ToDo, InReview o Done)
            else if (previousEstado == "InProgress")
            {
                if (!string.IsNullOrEmpty(previousDevId))
                {
                    await ClearDeveloperActiveTicketIfMatchAsync(previousDevId, id);
                }
                if (!string.IsNullOrEmpty(ticket.DeveloperId) && ticket.DeveloperId != previousDevId)
                {
                    await ClearDeveloperActiveTicketIfMatchAsync(ticket.DeveloperId, id);
                }
            }
            // Caso 3: El estado no cambió de/hacia InProgress, pero cambió el desarrollador asignado
            else if (previousDevId != ticket.DeveloperId)
            {
                // Si el nuevo dev tiene este ticket asignado como activo por alguna razón
                if (!string.IsNullOrEmpty(previousDevId))
                {
                    await ClearDeveloperActiveTicketIfMatchAsync(previousDevId, id);
                }
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var existing = await _ticketRepository.GetByIdAsync(id);
            if (existing == null) return NotFound();

            await _ticketRepository.DeleteAsync(id);

            // Si estaba asignado a algún desarrollador como activo, limpiarlo
            if (!string.IsNullOrEmpty(existing.DeveloperId))
            {
                await ClearDeveloperActiveTicketIfMatchAsync(existing.DeveloperId, id);
            }

            return NoContent();
        }

        // Helper para establecer el ticket activo de un desarrollador y suspender otras tareas en curso
        private async Task SyncDeveloperActiveTicketAsync(string developerId, string? activeTicketId)
        {
            var developer = await _developerRepository.GetByIdAsync(developerId);
            if (developer == null) return;

            // 1. Buscar otros tickets del desarrollador que estén en InProgress y pasarlos a ToDo
            var allTickets = await _ticketRepository.GetAllAsync();
            var otherActiveTickets = allTickets
                .Where(t => t.DeveloperId == developerId && t.Estado == "InProgress" && t.Id != activeTicketId)
                .ToList();

            foreach (var t in otherActiveTickets)
            {
                t.Estado = "ToDo";
                t.UpdatedAt = DateTime.UtcNow;
                await _ticketRepository.UpdateAsync(t.Id!, t);
            }

            // 2. Asignar el nuevo ticket activo al desarrollador
            developer.CurrentTicketId = activeTicketId;
            await _developerRepository.UpdateAsync(developerId, developer);
        }

        // Helper para limpiar el ticket activo del desarrollador si coincide con el ticket modificado
        private async Task ClearDeveloperActiveTicketIfMatchAsync(string developerId, string ticketId)
        {
            var developer = await _developerRepository.GetByIdAsync(developerId);
            if (developer != null && developer.CurrentTicketId == ticketId)
            {
                developer.CurrentTicketId = null;
                await _developerRepository.UpdateAsync(developerId, developer);
            }
        }
    }
}
