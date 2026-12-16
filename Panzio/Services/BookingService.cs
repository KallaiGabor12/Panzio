using Microsoft.EntityFrameworkCore;
using Panzio.Data;
using Panzio.DTOs;
using Panzio.Extensions;
using Panzio.Models;

namespace Panzio.Services;

public class BookingService
{
    private readonly HotelDbContext _context;

    private static readonly Dictionary<BookingStatus, HashSet<BookingStatus>> AllowedTransitions = new()
    {
        [BookingStatus.Pending] = [BookingStatus.Confirmed, BookingStatus.Cancelled],
        [BookingStatus.Confirmed] = [BookingStatus.CheckedIn, BookingStatus.Cancelled],
        [BookingStatus.CheckedIn] = [BookingStatus.CheckedOut],
        [BookingStatus.CheckedOut] = [],
        [BookingStatus.Cancelled] = []
    };

    public BookingService(HotelDbContext context)
    {
        _context = context;
    }
    public async Task<PagedResultDto<BookingGetDto>> GetBookingsAsync(
        int page = 1,
        int pageSize = 10,
        int? guestId = null,
        BookingStatus? status = null,
        DateOnly? periodStart = null,
        DateOnly? periodEnd = null)
    {
        var query = _context.Bookings.AsNoTracking();

        if (periodStart > periodEnd)
        {
            (periodStart, periodEnd) = (periodEnd, periodStart);
        }

        if (guestId.HasValue)
        {
            query = query.Where(booking => booking.GuestId == guestId.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(booking => booking.Status == status.Value);
        }

        if (periodStart.HasValue)
        {
            query = query.Where(booking => booking.CheckOut > periodStart.Value);
        }

        if (periodEnd.HasValue)
        {
            query = query.Where(booking => booking.CheckIn < periodEnd.Value);
        }

        return await query
            .OrderBy(b => b.Id)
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
            .ToPagedResultAsync(page, pageSize);
    }

    public async Task<(bool Success, string? Error, int? ErrorCode, BookingGetDto? Booking)> CreateBookingAsync(
        BookingPostDto dto)
    {
        var (error, errorCode, room, nights) = await ValidateBookingAsync(
            dto.GuestId,
            dto.RoomId,
            dto.CheckIn,
            dto.CheckOut,
            dto.NumberOfGuests,
            excludeBookingId: null);

        if (error != null || room == null)
        {
            return (false, error ?? "Invalid booking data.", errorCode ?? StatusCodes.Status400BadRequest, null);
        }

        var booking = new Booking
        {
            GuestId = dto.GuestId,
            RoomId = dto.RoomId,
            CheckIn = dto.CheckIn,
            CheckOut = dto.CheckOut,
            NumberOfGuests = dto.NumberOfGuests,
            Status = BookingStatus.Pending,
            TotalPrice = CalculateTotalPrice(nights, room.RoomType.PricePerNight),
            CreatedAt = DateTime.UtcNow
        };

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        var createdDto = await ProjectBookingToDtoAsync(booking.Id);
        return (true, null, null, createdDto);
    }

    public async Task<(bool Found, bool Success, string? Error, int? ErrorCode)> UpdateBookingAsync(
        int id,
        BookingPutDto dto)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null)
        {
            return (false, false, null, null);
        }

        var editError = ValidateBookingCanBeModified(booking);
        if (editError != null)
        {
            return (true, false, editError, StatusCodes.Status409Conflict);
        }

        var (error, errorCode, room, nights) = await ValidateBookingAsync(
            dto.GuestId,
            dto.RoomId,
            dto.CheckIn,
            dto.CheckOut,
            dto.NumberOfGuests,
            excludeBookingId: id);

        if (error != null || room == null)
        {
            return (true, false, error ?? "Invalid booking data.",
                errorCode ?? StatusCodes.Status400BadRequest);
        }

        booking.GuestId = dto.GuestId;
        booking.RoomId = dto.RoomId;
        booking.CheckIn = dto.CheckIn;
        booking.CheckOut = dto.CheckOut;
        booking.NumberOfGuests = dto.NumberOfGuests;
        booking.TotalPrice = CalculateTotalPrice(nights, room.RoomType.PricePerNight);

        await _context.SaveChangesAsync();
        return (true, true, null, null);
    }

    public async Task<(bool Found, bool Success, string? Error)> UpdateStatusAsync(int id, BookingStatus newStatus)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null)
        {
            return (false, false, null);
        }

        if (booking.Status == newStatus)
        {
            return (true, true, null);
        }

        var error = ValidateStatusTransition(booking, newStatus);
        if (error != null)
        {
            return (true, false, error);
        }

        booking.Status = newStatus;
        await _context.SaveChangesAsync();

        return (true, true, null);
    }

    public async Task<(bool Success, string? Error)> DeleteBookingAsync(int id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null)
        {
            return (false, $"Booking with ID {id} does not exist.");
        }

        _context.Bookings.Remove(booking);
        await _context.SaveChangesAsync();

        return (true, null);
    }

    // --- Reusable Validation & Domain Helpers ---

    public async Task<(string? Error, int? ErrorCode, Room? Room, int Nights)> ValidateBookingAsync(
        int guestId,
        int roomId,
        DateOnly checkIn,
        DateOnly checkOut,
        int numberOfGuests,
        int? excludeBookingId = null)
    {
        var dateError = ValidateDates(checkIn, checkOut);
        if (dateError != null)
        {
            return (dateError, StatusCodes.Status400BadRequest, null, 0);
        }

        var guestError = await ValidateGuestExistsAsync(guestId);
        if (guestError != null)
        {
            return (guestError, StatusCodes.Status404NotFound, null, 0);
        }

        var (roomError, roomErrorCode, room) = await ValidateRoomAsync(roomId, numberOfGuests);
        if (roomError != null || room == null)
        {
            return (roomError, roomErrorCode, null, 0);
        }

        var (overlapError, overlapErrorCode) =
            await ValidateNoOverlapAsync(roomId, checkIn, checkOut, excludeBookingId);
        if (overlapError != null)
        {
            return (overlapError, overlapErrorCode, null, 0);
        }

        return (null, null, room, CalculateNights(checkIn, checkOut));
    }

    public string? ValidateDates(DateOnly checkIn, DateOnly checkOut) =>
        checkOut <= checkIn ? "Check-out date must be later than check-in date." : null;

    public async Task<string?> ValidateGuestExistsAsync(int guestId) =>
        await _context.Guests.AnyAsync(g => g.Id == guestId)
            ? null
            : $"Guest with ID {guestId} does not exist.";

    public async Task<(string? Error, int? ErrorCode, Room? Room)> ValidateRoomAsync(
        int roomId,
        int numberOfGuests)
    {
        if (numberOfGuests < 1)
        {
            return ("Number of guests must be at least 1.", StatusCodes.Status400BadRequest, null);
        }

        var room = await _context.Rooms
            .Include(r => r.RoomType)
            .FirstOrDefaultAsync(r => r.Id == roomId);

        if (room == null)
        {
            return ($"Room with ID {roomId} does not exist.", StatusCodes.Status404NotFound, null);
        }

        if (!room.IsAvailable)
        {
            return ($"Room {room.Number} is currently not active/available for booking.",
                StatusCodes.Status409Conflict, null);
        }

        if (numberOfGuests > room.RoomType.Capacity)
        {
            return ($"Number of guests ({numberOfGuests}) exceeds room capacity ({room.RoomType.Capacity}).",
                StatusCodes.Status409Conflict, null);
        }

        return (null, null, room);
    }

    public async Task<(string? Error, int? ErrorCode)> ValidateNoOverlapAsync(
        int roomId,
        DateOnly checkIn,
        DateOnly checkOut,
        int? excludeBookingId = null)
    {
        var hasOverlap = await _context.Bookings
            .Where(b => b.RoomId == roomId && b.Status != BookingStatus.Cancelled)
            .Where(b => excludeBookingId == null || b.Id != excludeBookingId.Value)
            .AnyAsync(b => b.CheckIn < checkOut && checkIn < b.CheckOut);

        return hasOverlap
            ? ("The selected room is already booked for the given date range.", StatusCodes.Status409Conflict)
            : (null, null);
    }

    public string? ValidateBookingCanBeModified(Booking booking) =>
        booking.Status is BookingStatus.CheckedOut or BookingStatus.Cancelled
            ? $"Cannot modify a booking with status {booking.Status}."
            : null;

    public string? ValidateStatusTransition(Booking booking, BookingStatus newStatus)
    {
        var current = booking.Status;

        if (!AllowedTransitions.TryGetValue(current, out var nextStates) || !nextStates.Contains(newStatus))
        {
            return $"Invalid status transition from {current} to {newStatus}.";
        }

        if (newStatus != BookingStatus.Cancelled) return null;
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        return today >= booking.CheckIn ? "A booking can only be cancelled before the check-in date." : null;
    }

    public int CalculateNights(DateOnly checkIn, DateOnly checkOut) =>
        Math.Max(0, checkOut.DayNumber - checkIn.DayNumber);

    public decimal CalculateTotalPrice(int nights, decimal pricePerNight) =>
        nights * pricePerNight;

    private async Task<BookingGetDto> ProjectBookingToDtoAsync(int bookingId)
    {
        return await _context.Bookings
            .AsNoTracking()
            .Where(b => b.Id == bookingId)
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
    }
}