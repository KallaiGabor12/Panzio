using Microsoft.EntityFrameworkCore;
using Panzio.Data;
using Panzio.DTOs;
using Panzio.Extensions;
using Panzio.Models;

namespace Panzio.Services;

public class RoomService
{
    private readonly HotelDbContext _context;

    public RoomService(HotelDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResultDto<RoomGetDto>> GetRoomsAsync(
        int page = 1,
        int pageSize = 10,
        string? sortBy = null,
        bool descending = false)
    {
        var query = ApplySorting(_context.Rooms.AsNoTracking(), sortBy, descending);

        return await ProjectToDto(query).ToPagedResultAsync(page, pageSize);
    }

    public async Task<RoomGetDto?> GetRoomAsync(int id)
    {
        var query = _context.Rooms.AsNoTracking().Where(room => room.Id == id);

        return await ProjectToDto(query).FirstOrDefaultAsync();
    }

    public async Task<(bool Success, string? Error, int? ErrorCode, PagedResultDto<RoomGetDto>? Rooms)>
        SearchAvailableRoomsAsync(
            DateOnly checkIn,
            DateOnly checkOut,
            int numberOfGuests,
            int page = 1,
            int pageSize = 10,
            string? sortBy = null,
            bool descending = false)
    {
        if (checkOut <= checkIn)
        {
            return (false, "Check-out date must be later than check-in date.",
                StatusCodes.Status400BadRequest, null);
        }

        if (numberOfGuests < 1)
        {
            return (false, "Number of guests must be at least 1.", StatusCodes.Status400BadRequest, null);
        }

        var query = _context.Rooms
            .AsNoTracking()
            .Where(room =>
                room.IsAvailable &&
                room.RoomType.Capacity >= numberOfGuests &&
                !room.Bookings.Any(booking =>
                    booking.Status != BookingStatus.Cancelled &&
                    booking.CheckIn < checkOut &&
                    checkIn < booking.CheckOut));

        var rooms = await ProjectToDto(ApplySorting(query, sortBy, descending))
            .ToPagedResultAsync(page, pageSize);

        return (true, null, null, rooms);
    }

    public async Task<(bool Success, string? Error, int? ErrorCode, RoomGetDto? Room)> CreateRoomAsync(
        RoomPostDto dto)
    {
        var (error, errorCode, _) = await ValidateRoomDataAsync(dto.Number, dto.Floor, dto.RoomTypeId);
        if (error != null)
        {
            return (false, error, errorCode, null);
        }

        var room = new Room
        {
            Number = dto.Number,
            Floor = dto.Floor,
            RoomTypeId = dto.RoomTypeId,
            IsAvailable = dto.IsAvailable
        };

        _context.Rooms.Add(room);
        await _context.SaveChangesAsync();

        return (true, null, null, await GetRoomAsync(room.Id));
    }

    public async Task<(bool Found, bool Success, string? Error, int? ErrorCode)> UpdateRoomAsync(
        int id,
        RoomPutDto dto)
    {
        var room = await _context.Rooms.FindAsync(id);
        if (room == null)
        {
            return (false, false, null, null);
        }

        var (error, errorCode, capacity) = await ValidateRoomDataAsync(dto.Number, dto.Floor, dto.RoomTypeId, id);
        if (error != null)
        {
            return (true, false, error, errorCode);
        }

        if (room.IsAvailable && !dto.IsAvailable && await HasOpenBookingsAsync(id))
        {
            return (true, false, "A room with open bookings cannot be deactivated.",
                StatusCodes.Status409Conflict);
        }

        if (room.RoomTypeId != dto.RoomTypeId && await HasOpenBookingsAsync(id, minGuests: capacity + 1))
        {
            return (true, false, "The new room type is too small for the open bookings of this room.",
                StatusCodes.Status409Conflict);
        }

        room.Number = dto.Number;
        room.Floor = dto.Floor;
        room.RoomTypeId = dto.RoomTypeId;
        room.IsAvailable = dto.IsAvailable;

        await _context.SaveChangesAsync();
        return (true, true, null, null);
    }

    public async Task<(bool Found, bool Success, string? Error, int? ErrorCode)> DeleteRoomAsync(int id)
    {
        var room = await _context.Rooms.FindAsync(id);
        if (room == null)
        {
            return (false, false, null, null);
        }

        if (await _context.Bookings.AnyAsync(booking => booking.RoomId == id))
        {
            return (true, false, "Cannot delete a room with existing bookings. Deactivate it instead.",
                StatusCodes.Status409Conflict);
        }

        _context.Rooms.Remove(room);
        await _context.SaveChangesAsync();

        return (true, true, null, null);
    }

    private async Task<(string? Error, int? ErrorCode, int Capacity)> ValidateRoomDataAsync(
        int number,
        int floor,
        int roomTypeId,
        int? excludeRoomId = null)
    {
        if (number < 1 || floor < 0)
        {
            return ("Room number must be positive and floor cannot be negative.",
                StatusCodes.Status400BadRequest, 0);
        }

        var capacity = await _context.RoomTypes
            .Where(roomType => roomType.Id == roomTypeId)
            .Select(roomType => (int?)roomType.Capacity)
            .FirstOrDefaultAsync();

        if (capacity == null)
        {
            return ($"Room type with ID {roomTypeId} does not exist.", StatusCodes.Status404NotFound, 0);
        }

        var numberTaken = await _context.Rooms.AnyAsync(room =>
            room.Number == number &&
            (excludeRoomId == null || room.Id != excludeRoomId.Value));

        return numberTaken
            ? ($"A room with number {number} already exists.", StatusCodes.Status409Conflict, 0)
            : (null, null, capacity.Value);
    }

    private async Task<bool> HasOpenBookingsAsync(int roomId, int minGuests = 1)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        return await _context.Bookings.AnyAsync(booking =>
            booking.RoomId == roomId &&
            booking.NumberOfGuests >= minGuests &&
            booking.Status != BookingStatus.Cancelled &&
            booking.Status != BookingStatus.CheckedOut &&
            (booking.Status == BookingStatus.CheckedIn || booking.CheckOut > today));
    }

    private static IQueryable<Room> ApplySorting(IQueryable<Room> query, string? sortBy, bool descending)
    {
        var ordered = sortBy?.ToLowerInvariant() switch
        {
            "floor" => descending
                ? query.OrderByDescending(room => room.Floor)
                : query.OrderBy(room => room.Floor),
            "capacity" => descending
                ? query.OrderByDescending(room => room.RoomType.Capacity)
                : query.OrderBy(room => room.RoomType.Capacity),
            // SQLite has no native decimal type, so sort on a double.
            "price" => descending
                ? query.OrderByDescending(room => (double)room.RoomType.PricePerNight)
                : query.OrderBy(room => (double)room.RoomType.PricePerNight),
            _ => descending
                ? query.OrderByDescending(room => room.Number)
                : query.OrderBy(room => room.Number)
        };

        return ordered.ThenBy(room => room.Id);
    }

    private static IQueryable<RoomGetDto> ProjectToDto(IQueryable<Room> query) =>
        query.Select(room => new RoomGetDto(
            room.Id,
            room.Number,
            room.Floor,
            room.RoomTypeId,
            room.IsAvailable));
}