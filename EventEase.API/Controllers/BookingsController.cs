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
    [Authorize]
    public class BookingsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BookingsController(AppDbContext context)
        {
            _context = context;
        }

        // Logged-in user ki booking history
        [HttpGet("my")]
        public async Task<ActionResult<IEnumerable<BookingResponseDto>>> GetMyBookings()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out int userId))
                return Unauthorized();

            var bookings = await _context.Bookings
                .Include(b => b.Event)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BookedAt)
                .Select(b => new BookingResponseDto
                {
                    Id = b.Id,
                    EventId = b.EventId,
                    EventTitle = b.Event != null ? b.Event.Title : string.Empty,
                    EventDate = b.Event != null ? b.Event.EventDate : DateTime.MinValue,
                    BookedAt = b.BookedAt,
                    Status = b.Status
                })
                .ToListAsync();

            return Ok(bookings);
        }

        // Event book karna (duplicate aur capacity check ke saath)
        [HttpPost("{eventId}")]
        public async Task<ActionResult<BookingResponseDto>> BookEvent(int eventId)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out int userId))
                return Unauthorized();

            var ev = await _context.Events
                .Include(e => e.Bookings)
                .FirstOrDefaultAsync(e => e.Id == eventId);

            if (ev == null)
                return NotFound("Event not found.");

            if (!ev.IsPublished)
                return BadRequest("Event is not published yet.");

            var existing = await _context.Bookings
                .FirstOrDefaultAsync(b => b.EventId == eventId && b.UserId == userId);

            if (existing != null && existing.Status == "Confirmed")
                return BadRequest("You have already booked this event.");

            var confirmedCount = ev.Bookings.Count(b => b.Status == "Confirmed");
            if (confirmedCount >= ev.Capacity)
                return BadRequest("Event capacity is full.");

            if (existing != null)
            {
                existing.Status = "Confirmed";
                existing.BookedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                return Ok(new BookingResponseDto
                {
                    Id = existing.Id,
                    EventId = ev.Id,
                    EventTitle = ev.Title,
                    EventDate = ev.EventDate,
                    BookedAt = existing.BookedAt,
                    Status = existing.Status
                });
            }

            var booking = new Booking
            {
                EventId = eventId,
                UserId = userId,
                BookedAt = DateTime.UtcNow,
                Status = "Confirmed"
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return Ok(new BookingResponseDto
            {
                Id = booking.Id,
                EventId = ev.Id,
                EventTitle = ev.Title,
                EventDate = ev.EventDate,
                BookedAt = booking.BookedAt,
                Status = booking.Status
            });
        }

        // Booking cancel karna
        [HttpDelete("{bookingId}")]
        public async Task<IActionResult> CancelBooking(int bookingId)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out int userId))
                return Unauthorized();

            var booking = await _context.Bookings.FindAsync(bookingId);
            if (booking == null)
                return NotFound("Booking not found.");

            var role = User.FindFirstValue(ClaimTypes.Role);
            if (role != "SuperAdmin" && booking.UserId != userId)
                return Forbid();

            booking.Status = "Cancelled";
            await _context.SaveChangesAsync();

            return Ok("Booking cancelled.");
        }
    }
}