using Microsoft.AspNetCore.Mvc;
using Panzio.DTOs;
using Panzio.Services;

namespace Panzio.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
        private readonly ReviewService _reviewService;

        public ReviewController(ReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        // GET: api/Review?page=1&pageSize=10
        [HttpGet]
        public async Task<ActionResult<PagedResultDto<ReviewGetDto>>> GetReviews(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            return Ok(await _reviewService.GetReviewsAsync(page, pageSize));
        }

        // GET: api/Review/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ReviewGetDto>> GetReview(int id)
        {
            var review = await _reviewService.GetReviewAsync(id);
            return review == null ? NotFound() : Ok(review);
        }

        // PUT: api/Review/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutReview(int id, ReviewPutDto dto)
        {
            return await _reviewService.UpdateReviewAsync(id, dto) ? NoContent() : NotFound();
        }

        // POST: api/Review
        [HttpPost]
        public async Task<ActionResult<ReviewGetDto>> PostReview(ReviewPostDto dto)
        {
            var (review, errorCode, error) = await _reviewService.CreateReviewAsync(dto);
            if (errorCode.HasValue)
            {
                return StatusCode(errorCode.Value, error);
            }

            return CreatedAtAction(nameof(GetReview), new { id = review!.Id }, review);
        }

        // DELETE: api/Review/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            return await _reviewService.DeleteReviewAsync(id) ? NoContent() : NotFound();
        }
    }
}
