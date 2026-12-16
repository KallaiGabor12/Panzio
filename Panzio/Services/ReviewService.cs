using Microsoft.EntityFrameworkCore;
using Panzio.Data;
using Panzio.DTOs;
using Panzio.Extensions;
using Panzio.Models;

namespace Panzio.Services;

public class ReviewService
{
    private readonly HotelDbContext _context;

    public ReviewService(HotelDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResultDto<ReviewGetDto>> GetReviewsAsync(int page = 1, int pageSize = 10)
    {
        return await _context.Reviews
            .AsNoTracking()
            .OrderBy(review => review.Id)
            .Select(review => new ReviewGetDto(
                review.Id,
                review.BookingId,
                review.Rating,
                review.Comment,
                review.CreatedAt
            ))
            .ToPagedResultAsync(page, pageSize);
    }

    public async Task<ReviewGetDto?> GetReviewAsync(int id)
    {
        return await _context.Reviews
            .AsNoTracking()
            .Where(review => review.Id == id)
            .Select(review => new ReviewGetDto(
                review.Id,
                review.BookingId,
                review.Rating,
                review.Comment,
                review.CreatedAt
            ))
            .FirstOrDefaultAsync();
    }

    public async Task<(ReviewGetDto? Review, int? ErrorCode, string? Error)> CreateReviewAsync(
        ReviewPostDto dto)
    {
        var booking = await _context.Bookings.FindAsync(dto.BookingId);
        if (booking == null)
        {
            return (null, StatusCodes.Status404NotFound,
                $"Booking with ID {dto.BookingId} does not exist.");
        }

        if (booking.Status != BookingStatus.CheckedOut)
        {
            return (null, StatusCodes.Status409Conflict,
                "A review can only be added to a completed booking.");
        }

        if (await _context.Reviews.AnyAsync(review => review.BookingId == dto.BookingId))
        {
            return (null, StatusCodes.Status409Conflict, "This booking already has a review.");
        }

        var review = new Review
        {
            BookingId = dto.BookingId,
            Rating = dto.Rating,
            Comment = dto.Comment,
            CreatedAt = DateTime.UtcNow
        };

        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        return (await GetReviewAsync(review.Id), null, null);
    }

    public async Task<bool> UpdateReviewAsync(int id, ReviewPutDto dto)
    {
        var review = await _context.Reviews.FindAsync(id);
        if (review == null)
        {
            return false;
        }

        review.Rating = dto.Rating;
        review.Comment = dto.Comment;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteReviewAsync(int id)
    {
        var review = await _context.Reviews.FindAsync(id);
        if (review == null)
        {
            return false;
        }

        _context.Reviews.Remove(review);
        await _context.SaveChangesAsync();
        return true;
    }
}
