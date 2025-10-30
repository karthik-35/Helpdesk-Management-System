using System.Linq;
using Helpdesk.Data;
using Helpdesk.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController : ControllerBase
    {
        private readonly HelpdeskContext _db;
        public TicketsController(HelpdeskContext db) => _db = db;

        // GET api/tickets?status=New&priority=High&page=1&pageSize=20&search=text
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] TicketStatus? status, [FromQuery] TicketPriority? priority, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null)
        {
            var q = _db.Tickets.AsQueryable();

            if (status.HasValue) q = q.Where(t => t.Status == status.Value);
            if (priority.HasValue) q = q.Where(t => t.Priority == priority.Value);
            if (!string.IsNullOrWhiteSpace(search)) q = q.Where(t => t.Title.Contains(search) || (t.Description ?? "").Contains(search));

            var total = await q.CountAsync();
            var items = await q.OrderByDescending(t => t.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new { total, items });
        }

        // GET api/tickets/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var t = await _db.Tickets.FindAsync(id);
            return t is null ? NotFound() : Ok(t);
        }

        // POST api/tickets
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Ticket ticket)
        {
            ticket.CreatedAt = DateTime.UtcNow;
            _db.Tickets.Add(ticket);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = ticket.Id }, ticket);
        }

        // PUT api/tickets/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Put(int id, [FromBody] Ticket input)
        {
            var t = await _db.Tickets.FindAsync(id);
            if (t is null) return NotFound();

            t.Title = input.Title;
            t.Description = input.Description;
            t.Priority = input.Priority;
            t.AssignedTo = input.AssignedTo;
            t.Tags = input.Tags;
            t.Status = input.Status;
            t.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return Ok(t);
        }

        // PATCH api/tickets/5/status/Resolved
        [HttpPatch("{id:int}/status/{status}")]
        public async Task<IActionResult> UpdateStatus(int id, TicketStatus status)
        {
            var t = await _db.Tickets.FindAsync(id);
            if (t is null) return NotFound();
            t.Status = status;
            t.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return Ok(t);
        }

        // DELETE api/tickets/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var t = await _db.Tickets.FindAsync(id);
            if (t is null) return NotFound();
            _db.Tickets.Remove(t);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
