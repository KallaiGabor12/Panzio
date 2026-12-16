using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Panzio.Data;
using Panzio.DTOs;
using Panzio.Models;
using Panzio.Services;

namespace Panzio.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly HotelDbContext _context;
        private readonly BookingService _bookingService;

        public BookingsController(HotelDbContext context, BookingService bookingService)
        {
            _context = context;
            _bookingService = bookingService;
        }

        // GET: api/Bookings
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookingGetDto>>> GetBookings()
        {
            var bookings = await _context.Bookings
                .Select(b => new BookingGetDto(
                    b.Id,
                    b.GuestId,
                    b.Guest.Name,
                    b.RoomId,
                    b.Room.Number,
                    b.Room.RoomType.Name,
                    b.CheckIn,
                    b.CheckOut,
                    b.NumberOfGuests,
                    b.Status,
                    b.TotalPrice,
                    b.CreatedAt
                ))
                .ToListAsync();

            return Ok(bookings);
        }

        // GET: api/Bookings/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<BookingGetDto>> GetBooking(int id)
        {
            var booking = await _context.Bookings
                .Where(b => b.Id == id)
                .Select(b => new BookingGetDto(
                    b.Id,
                    b.GuestId,
                    b.Guest.Name,
                    b.RoomId,
                    b.Room.Number,
                    b.Room.RoomType.Name,
                    b.CheckIn,
                    b.CheckOut,
                    b.NumberOfGuests,
                    b.Status,
                    b.TotalPrice,
                    b.CreatedAt
                ))
                .FirstOrDefaultAsync();

            if (booking == null)
            {
                return NotFound();
            }

            return booking;
        }

        // PUT: api/Bookings/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutBooking(int id, BookingPutDto dto)
        {
            var (found, success, error) = await _bookingService.UpdateBookingAsync(id, dto);

            if (!found)
            {
                return NotFound();
            }

            if (!success)
            {
                return BadRequest(error);
            }
            
            return NoContent();
        }

        // POST: api/Bookings
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<BookingGetDto>> PostBooking(BookingPostDto dto)
        {
            var (success, error, createdDto) = await _bookingService.CreateBookingAsync(dto);

            if (!success || createdDto == null)
            {
                return BadRequest(error);
            }
            
            return CreatedAtAction(nameof(GetBooking), new { id = createdDto.Id }, createdDto);
        }
        // PATCH: api/Bookings/5/status
        [HttpPatch("{id:int}/status/{newStatus}")]
        public async Task<IActionResult> UpdateBookingStatus(int id, BookingStatus newStatus)
        {
            var (found, success, error) = await _bookingService.UpdateStatusAsync(id, newStatus);

            if (!found)
            {
                return NotFound();
            }

            if (!success)
            {
                return BadRequest(error);
            }
            
            return NoContent();
        }

        // DELETE: api/Bookings/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteBooking(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null)
            {
                return NotFound();
            }
            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();
            
            return NoContent();
        }
    }
}
