using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Panzio.Data;
using Panzio.DTOs;
using Panzio.Models;

namespace Panzio.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly HotelDbContext _context;

        public BookingsController(HotelDbContext context)
        {
            _context = context;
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
            var booking = await _context.Bookings.FindAsync(id);

            if (booking == null)
            {
                return NotFound();
            }
            
            var room = await _context.Rooms
                .Include(r => r.RoomType)
                .FirstOrDefaultAsync(r => r.Id == dto.RoomId);

            if (room == null)
            {
                return BadRequest($"Room with ID {dto.RoomId} does not exist.");
            }
            
            var nights = Math.Max(1, dto.CheckOut.DayNumber - dto.CheckIn.DayNumber);
            
            booking.GuestId = dto.GuestId;
            booking.RoomId = dto.RoomId;
            booking.CheckIn = dto.CheckIn;
            booking.CheckOut = dto.CheckOut;
            booking.NumberOfGuests = dto.NumberOfGuests;
            booking.TotalPrice = nights * room.RoomType.PricePerNight;
            
            await _context.SaveChangesAsync();
            
            return NoContent();
        }

        // POST: api/Bookings
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<BookingGetDto>> PostBooking(BookingPostDto dto)
        {
            var room = await _context.Rooms
                .Include(r => r.RoomType)
                .FirstOrDefaultAsync(r => r.Id == dto.RoomId);
            if (room == null)
            {
                return BadRequest($"Room with ID {dto.RoomId} does not exist.");
            }
            
            var nights = Math.Max(1, dto.CheckOut.DayNumber - dto.CheckIn.DayNumber);

            var booking = new Booking()
            {
                GuestId = dto.GuestId,
                RoomId = dto.RoomId,
                CheckIn = dto.CheckIn,
                CheckOut = dto.CheckOut,
                NumberOfGuests = dto.NumberOfGuests,
                Status = BookingStatus.Pending,
                TotalPrice = nights * room.RoomType.PricePerNight,
                CreatedAt = DateTime.UtcNow
            };
            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();
            
            var createdDto = await _context.Bookings
                .Where(b => b.Id == booking.Id)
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
                .FirstAsync();
            
            return CreatedAtAction(nameof(GetBooking), new { id = booking.Id }, createdDto);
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
