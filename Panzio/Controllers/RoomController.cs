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
    public class RoomController : ControllerBase
    {
        private readonly HotelDbContext _context;

        private readonly RoomService _roomService;

        public RoomController(HotelDbContext context, RoomService roomService)
        {
            _context = context;
            _roomService = roomService;
        }

        // GET: api/Room
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoomGetDto>>> GetRooms()
        {
            var rooms = await _context.Rooms
                .Select(room => new RoomGetDto(
                    room.Id,
                    room.Number,
                    room.Floor,
                    room.RoomTypeId,
                    room.IsAvailable
                ))
                .ToListAsync();
            
            return Ok(rooms);
        }

        // GET: api/Room/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<RoomGetDto>> GetRoom(int id)
        {
            var room = await _context.Rooms
                .Where(r => r.Id == id)
                .Select(room => new RoomGetDto(
                    room.Id,
                    room.Number,
                    room.Floor,
                    room.RoomTypeId,
                    room.IsAvailable
                ))
                .FirstOrDefaultAsync();

            if (room == null)
            {
                return NotFound();
            }

            return Ok(room);
        }

        // PUT: api/Room/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutRoom(int id, RoomPutDto dto)
        {
            var room = await _context.Rooms.FindAsync(id);

            if (room == null)
            {
                return NotFound();
            }
            
            room.Number = dto.Number;
            room.Floor = dto.Floor;
            room.RoomTypeId = dto.RoomTypeId;
            room.IsAvailable = dto.IsAvailable;
            
            await _context.SaveChangesAsync();
            
            return NoContent();
        }

        // POST: api/Room
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<RoomGetDto>> PostRoom(RoomPostDto dto)
        {
            var room = new Room()
            {
                Number = dto.Number,
                Floor = dto.Floor,
                RoomTypeId = dto.RoomTypeId,
                IsAvailable = dto.IsAvailable
            };
            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();
            
            var createdDto = await _context.Rooms
                .Where(r => r.Id == room.Id)
                .Select(r => new RoomGetDto(
                    r.Id,
                    r.Number,
                    r.Floor,
                    r.RoomTypeId,
                    r.IsAvailable
                ))
                .FirstOrDefaultAsync();
            
            return CreatedAtAction(nameof(GetRoom), new { id = room.Id }, createdDto);
        }

        // DELETE: api/Room/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteRoom(int id)
        {
            var room = await _context.Rooms.FindAsync(id);
            if (room == null)
            {
                return NotFound();
            }

            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool RoomExists(int id)
        {
            return _context.Rooms.Any(e => e.Id == id);
        }
    }
}
