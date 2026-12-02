using System.Security.Claims;
using EventEase.API.Data;
using EventEase.API.DTOs;
using EventEase.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventEase.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EventsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EventResponseDto>>> GetEvents()
        {
            var query = _context.Events
                .Include(e => e.Organiser)
                .Include(e => e.Bookings)
                .AsQueryable();

            var role = User.FindFirstValue(ClaimTypes.Role);
            if (role != "SuperAdmin" && role != "Organiser")
            {
                query = query.Where(e => e.IsPublished);
            }

            var events = await query
                .OrderBy(e => e.EventDate)
                .Select(e => new EventResponseDto
                {
                    Id = e.Id,
                    Title = e.Title,
                    Description = e.Description,
                    Location = e.Location,
                    EventDate = e.EventDate,
                    Capacity = e.Capacity,
                    IsPublished = e.IsPublished,
                    OrganiserName = e.Organiser != null ? e.Organiser.FullName : "Unknown",
                    BookedCount = e.Bookings.Count(b => b.Status == "Confirmed")
                })
                .ToListAsync();

            return Ok(events);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EventResponseDto>> GetEvent(int id)
        {
            var ev = await _context.Events
                .Include(e => e.Organiser)
                .Include(e => e.Bookings)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (ev == null)
                return NotFound("Event not found.");

            return Ok(new EventResponseDto
            {
                Id = ev.Id,
                Title = ev.Title,
                Description = ev.Description,
                Location = ev.Location,
                EventDate = ev.EventDate,
                Capacity = ev.Capacity,
                IsPublished = ev.IsPublished,
                OrganiserName = ev.Organiser?.FullName ?? "Unknown",
                BookedCount = ev.Bookings.Count(b => b.Status == "Confirmed")
            });
        }

        [Authorize(Roles = "Organiser,SuperAdmin")]
        [HttpPost]
        public async Task<ActionResult<EventResponseDto>> CreateEvent(CreateEventDto request)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out int userId))
                return Unauthorized();

            var ev = new Event
            {
                Title = request.Title,
                Description = request.Description,
                Location = request.Location,
                EventDate = request.EventDate,
                Capacity = request.Capacity,
                IsPublished = false,
                OrganiserId = userId
            };

            _context.Events.Add(ev);
            await _context.SaveChangesAsync();

            var organiserName = User.FindFirstValue(ClaimTypes.Name) ?? "Organiser";

            return CreatedAtAction(nameof(GetEvent), new { id = ev.Id }, new EventResponseDto
            {
                Id = ev.Id,
                Title = ev.Title,
                Description = ev.Description,
                Location = ev.Location,
                EventDate = ev.EventDate,
                Capacity = ev.Capacity,
                IsPublished = ev.IsPublished,
                OrganiserName = organiserName,
                BookedCount = 0
            });
        }

        [Authorize(Roles = "Organiser,SuperAdmin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEvent(int id, UpdateEventDto request)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null)
                return NotFound("Event not found.");

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role);
            if (role != "SuperAdmin" && ev.OrganiserId.ToString() != userIdClaim)
                return Forbid();

            ev.Title = request.Title;
            ev.Description = request.Description;
            ev.Location = request.Location;
            ev.EventDate = request.EventDate;
            ev.Capacity = request.Capacity;
            ev.IsPublished = request.IsPublished;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [Authorize(Roles = "Organiser,SuperAdmin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEvent(int id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null)
                return NotFound("Event not found.");

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role);
            if (role != "SuperAdmin" && ev.OrganiserId.ToString() != userIdClaim)
                return Forbid();

            _context.Events.Remove(ev);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}