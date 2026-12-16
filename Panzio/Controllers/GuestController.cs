using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Panzio.Data;
using Panzio.DTOs;
using Panzio.Models;

namespace Panzio.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GuestController : ControllerBase
    {
        private readonly HotelDbContext _context;

        public GuestController(HotelDbContext context)
        {
            _context = context;
        }

        // GET: api/Guest
        [HttpGet]
        public async Task<ActionResult<IEnumerable<GuestGetDto>>> GetGuests()
        {
            var guests = await _context.Guests
                .Select(guest => new GuestGetDto(
                    guest.Id,
                    guest.Name,
                    guest.Email,
                    guest.Phone,
                    guest.RegisteredAt))
                .ToListAsync();
            
            return Ok(guests);
        }

        // GET: api/Guest/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<GuestGetDto>> GetGuest(int id)
        {
            var guest = await _context.Guests
                .Where(guest => guest.Id == id)
                .Select(guest => new GuestGetDto(
                    guest.Id,
                    guest.Name,
                    guest.Email,
                    guest.Phone,
                    guest.RegisteredAt))
                .FirstOrDefaultAsync();

            if (guest == null)
            {
                return NotFound();
            }

            return guest;
        }

        // PUT: api/Guest/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutGuest(int id, GuestPutDto dto)
        {
            var guest = await _context.Guests.FindAsync(id);

            if (guest == null)
            {
                return NotFound();
            }
            guest.Name = dto.Name;
            guest.Email = dto.Email;
            guest.Phone = dto.Phone;
            
            await _context.SaveChangesAsync();
            
            return  NoContent();
        }

        // POST: api/Guest
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<GuestGetDto>> PostGuest(GuestPostDto dto)
        {
            var guest = new Guest()
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone
            };
            _context.Guests.Add(guest);
            await _context.SaveChangesAsync();
            
            var createdDto = await _context.Guests
                .Where(g => g.Id == guest.Id)
                .Select(g => new GuestGetDto(
                    g.Id,
                    g.Name,
                    g.Email,
                    g.Phone,
                    g.RegisteredAt))
                .FirstAsync();
            
            return CreatedAtAction(nameof(GetGuest), new { id = guest.Id }, createdDto);
        }

        // DELETE: api/Guest/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteGuest(int id)
        {
            var guest = await _context.Guests.FindAsync(id);
            if (guest == null)
            {
                return NotFound();
            }

            _context.Guests.Remove(guest);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool GuestExists(int id)
        {
            return _context.Guests.Any(e => e.Id == id);
        }
    }
}
