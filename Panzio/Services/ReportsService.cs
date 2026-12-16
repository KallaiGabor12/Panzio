using Microsoft.EntityFrameworkCore;
using Panzio.Data;
using Panzio.DTOs;
using Panzio.Extensions;
using Panzio.Models;

namespace Panzio.Services;

public class ReportsService
{
    private readonly HotelDbContext _context;

    public ReportsService(HotelDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResultDto<RoomTypeOccupancyDto>> GetRoomTypeOccupancyAsync(
        DateOnly periodStart,
        DateOnly periodEnd,
        int page = 1,
        int pageSize = 10)
    {
        return await _context.RoomTypes
            .AsNoTracking()
            .Select(roomType => new
            {
                roomType.Id,
                roomType.Name,
                ActiveRoomCount = roomType.Rooms.Count(room => room.IsAvailable),
                OccupiedRoomCount = roomType.Rooms.Count(room =>
                    room.IsAvailable &&
                    room.Bookings.Any(booking =>
                        booking.Status != BookingStatus.Cancelled &&
                        booking.CheckIn < periodEnd &&
                        booking.CheckOut > periodStart))
            })
            .OrderBy(roomType => roomType.Id)
            .Select(roomType => new RoomTypeOccupancyDto(
                roomType.Id,
                roomType.Name,
                roomType.ActiveRoomCount,
                roomType.OccupiedRoomCount,
                roomType.ActiveRoomCount == 0
                    ? 0
                    : roomType.OccupiedRoomCount * 100.0 / roomType.ActiveRoomCount
            ))
            .ToPagedResultAsync(page, pageSize);
    }

    public async Task<RevenueReportDto> GetRevenueAsync(DateOnly periodStart, DateOnly periodEnd)
    {
        var result = await _context.Bookings
            .AsNoTracking()
            .Where(booking =>
                booking.Status != BookingStatus.Cancelled &&
                booking.CheckIn >= periodStart &&
                booking.CheckIn < periodEnd)
            .GroupBy(_ => 1)
            .Select(bookings => new
            {
                BookingCount = bookings.Count(),
                TotalRevenue = bookings.Sum(booking => booking.TotalPrice)
            })
            .ToListAsync();

        var totals = result.FirstOrDefault();

        return new RevenueReportDto(
            periodStart,
            periodEnd,
            totals?.BookingCount ?? 0,
            totals?.TotalRevenue ?? 0m
        );
    }

    public async Task<List<RoomAverageRatingDto>> GetRoomAverageRatingsAsync()
    {
        return await _context.Rooms
            .AsNoTracking()
            .OrderBy(room => room.Number)
            .Select(room => new RoomAverageRatingDto(
                room.Id,
                room.Number,
                room.RoomType.Name,
                _context.Reviews.Count(review => review.Booking.RoomId == room.Id),
                _context.Reviews
                    .Where(review => review.Booking.RoomId == room.Id)
                    .Average(review => (double?)review.Rating)
            ))
            .ToListAsync();
    }

    public async Task<PagedResultDto<TopGuestDto>> GetTopGuestsAsync(int page = 1, int pageSize = 10)
    {
        var bookingCounts = _context.Bookings
            .AsNoTracking()
            .Where(booking => booking.Status != BookingStatus.Cancelled)
            .GroupBy(booking => booking.GuestId)
            .Select(bookings => new
            {
                GuestId = bookings.Key,
                BookingCount = bookings.Count()
            });

        var topGuests = bookingCounts
            .Join(
                _context.Guests.AsNoTracking(),
                bookingCount => bookingCount.GuestId,
                guest => guest.Id,
                (bookingCount, guest) => new
                {
                    bookingCount.GuestId,
                    guest.Name,
                    bookingCount.BookingCount
                })
            .OrderByDescending(guest => guest.BookingCount)
            .ThenBy(guest => guest.GuestId)
            .Select(guest => new TopGuestDto(
                guest.GuestId,
                guest.Name,
                guest.BookingCount
            ));

        return await topGuests.ToPagedResultAsync(page, pageSize);
    }
}
