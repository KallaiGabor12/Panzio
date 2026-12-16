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
    public class RoomTypeController : ControllerBase
    {
        private readonly HotelDbContext _context;

        private readonly RoomTypeService _roomTypeService;

        public RoomTypeController(HotelDbContext context, RoomTypeService roomTypeService)
        {
            _context = context;
            _roomTypeService = roomTypeService;
        }

        // GET: api/RoomType
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoomTypeGetDto>>> GetRoomTypes()
        {
            var roomTypes = await _context.RoomTypes
                .Select(roomType => new RoomTypeGetDto(
                    roomType.Id,
                    roomType.Name,
                    roomType.Capacity,
                    roomType.PricePerNight,
                    roomType.Description))
                .ToListAsync();

            return Ok(roomTypes);
        }

        // GET: api/RoomType/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<RoomTypeGetDto>> GetRoomType(int id)
        {
            var roomType = await _context.RoomTypes
                .Where(roomType => roomType.Id == id)
                .Select(roomType => new RoomTypeGetDto(
                    roomType.Id,
                    roomType.Name,
                    roomType.Capacity,
                    roomType.PricePerNight,
                    roomType.Description))
                .FirstOrDefaultAsync();

            if (roomType == null)
            {
                return NotFound();
            }

            return Ok(roomType);
        }

        // PUT: api/RoomType/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutRoomType(int id, RoomTypePutDto dto)
        {
            var roomType = await _context.RoomTypes.FindAsync(id);

            if (roomType == null)
            {
                return NotFound();
            }
            
            roomType.Name = dto.Name;
            roomType.Capacity = dto.Capacity;
            roomType.PricePerNight = dto.PricePerNight;
            roomType.Description = dto.Description;
            
            await _context.SaveChangesAsync();
            
            return NoContent();
        }

        // POST: api/RoomType
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<RoomTypeGetDto>> PostRoomType(RoomTypePostDto dto)
        {
            var roomType = new RoomType()
            {
                Name = dto.Name,
                Capacity = dto.Capacity,
                PricePerNight = dto.PricePerNight,
                Description = dto.Description
            };
            _context.RoomTypes.Add(roomType);
            await _context.SaveChangesAsync();
            
            var createdDto = await _context.RoomTypes
                .Where(rT => rT.Id == roomType.Id)
                .Select(rT => new RoomTypeGetDto(
                    rT.Id,
                    rT.Name,
                    rT.Capacity,
                    rT.PricePerNight,
                    rT.Description))
                .FirstOrDefaultAsync();
            
            return CreatedAtAction(nameof(GetRoomType), new { id = roomType.Id }, createdDto);
        }
        // DELETE: api/RoomType/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteRoomType(int id)
        {
            var roomType = await _context.RoomTypes.FindAsync(id);
            if (roomType == null)
            {
                return NotFound();
            }

            _context.RoomTypes.Remove(roomType);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool RoomTypeExists(int id)
        {
            return _context.RoomTypes.Any(e => e.Id == id);
        }
    }
}
