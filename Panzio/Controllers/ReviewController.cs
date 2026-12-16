using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Panzio.Data;
using Panzio.DTOs;
using Panzio.Models;

namespace Panzio.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
        private readonly HotelDbContext _context;

        public ReviewController(HotelDbContext context)
        {
            _context = context;
        }

        // GET: api/Review
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ReviewGetDto>>> GetReviews()
        {
            var reviews = await _context.Reviews
                .Select(review => new ReviewGetDto(
                    review.Id,
                    review.BookingId,
                    review.Rating,
                    review.Comment,
                    review.CreatedAt))
                .ToListAsync();

            return Ok(reviews);
        }

        // GET: api/Review/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ReviewGetDto>> GetReview(int id)
        {
            var review = await _context.Reviews
                .Where(r => r.Id == id)
                .Select(r => new ReviewGetDto(
                    r.Id,
                    r.BookingId,
                    r.Rating,
                    r.Comment,
                    r.CreatedAt))
                .FirstOrDefaultAsync();

            if (review == null)
            {
                return NotFound();
            }

            return review;
        }

        // PUT: api/Review/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutReview(int id, ReviewPutDto dto)
        {
            var review = await _context.Reviews.FindAsync(id);

            if (review == null)
            {
                return NotFound();
            }
            
            review.Rating = dto.Rating;
            review.Comment = dto.Comment;
            
            await _context.SaveChangesAsync();
            
            return NoContent();
        }

        // POST: api/Review
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<ReviewGetDto>> PostReview(ReviewPostDto dto)
        {
            var review = new Review
            {
                BookingId = dto.BookingId,
                Rating = dto.Rating,
                Comment = dto.Comment,
                CreatedAt = DateTime.UtcNow
            };
            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();
            
            var createdDto = await  _context.Reviews
                .Where(r => r.Id == review.Id)
                .Select(r => new ReviewGetDto(
                    r.Id,
                    r.BookingId,
                    r.Rating,
                    r.Comment,
                    r.CreatedAt))
                .FirstAsync();

            return CreatedAtAction(nameof(GetReview), new { id = review.Id }, createdDto);
        }

        // DELETE: api/Review/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null)
            {
                return NotFound();
            }

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ReviewExists(int id)
        {
            return _context.Reviews.Any(e => e.Id == id);
        }
    }
}
