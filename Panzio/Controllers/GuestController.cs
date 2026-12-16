using Microsoft.AspNetCore.Mvc;
using Panzio.DTOs;
using Panzio.Services;

namespace Panzio.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GuestController : ControllerBase
    {
        private readonly GuestService _guestService;

        public GuestController(GuestService guestService)
        {
            _guestService = guestService;
        }

        // GET: api/Guest?page=1&pageSize=10
        [HttpGet]
        public async Task<ActionResult<PagedResultDto<GuestGetDto>>> GetGuests(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            return Ok(await _guestService.GetGuestsAsync(page, pageSize));
        }

        // GET: api/Guest/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<GuestGetDto>> GetGuest(int id)
        {
            var guest = await _guestService.GetGuestAsync(id);
            return guest == null ? NotFound() : Ok(guest);
        }

        // PUT: api/Guest/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutGuest(int id, GuestPutDto dto)
        {
            var (found, errorCode, error) = await _guestService.UpdateGuestAsync(id, dto);
            if (!found)
            {
                return NotFound();
            }

            if (errorCode.HasValue)
            {
                return StatusCode(errorCode.Value, error);
            }

            return NoContent();
        }

        // POST: api/Guest
        [HttpPost]
        public async Task<ActionResult<GuestGetDto>> PostGuest(GuestPostDto dto)
        {
            var (guest, errorCode, error) = await _guestService.CreateGuestAsync(dto);
            if (errorCode.HasValue)
            {
                return StatusCode(errorCode.Value, error);
            }

            return CreatedAtAction(nameof(GetGuest), new { id = guest!.Id }, guest);
        }

        // DELETE: api/Guest/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteGuest(int id)
        {
            var (found, errorCode, error) = await _guestService.DeleteGuestAsync(id);
            if (!found)
            {
                return NotFound();
            }

            if (errorCode.HasValue)
            {
                return StatusCode(errorCode.Value, error);
            }

            return NoContent();
        }
    }
}
