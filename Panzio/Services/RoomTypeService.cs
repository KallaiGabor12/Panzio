using Microsoft.EntityFrameworkCore;
using Panzio.Data;
using Panzio.DTOs;
using Panzio.Extensions;
using Panzio.Models;

namespace Panzio.Services;

public class RoomTypeService
{
    private readonly HotelDbContext _context;

    public RoomTypeService(HotelDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResultDto<RoomTypeGetDto>> GetRoomTypesAsync(
        int page = 1,
        int pageSize = 10,
        string? sortBy = null,
        bool descending = false)
    {
        var query = ApplySorting(_context.RoomTypes.AsNoTracking(), sortBy, descending);

        return await ProjectToDto(query).ToPagedResultAsync(page, pageSize);
    }

    public async Task<RoomTypeGetDto?> GetRoomTypeAsync(int id)
    {
        var query = _context.RoomTypes.AsNoTracking().Where(roomType => roomType.Id == id);

        return await ProjectToDto(query).FirstOrDefaultAsync();
    }

    public async Task<(bool Success, string? Error, int? ErrorCode, RoomTypeGetDto? RoomType)>
        CreateRoomTypeAsync(RoomTypePostDto dto)
    {
        var name = dto.Name.Trim();

        if (await NameExistsAsync(name))
        {
            return (false, "A room type with this name already exists.",
                StatusCodes.Status409Conflict, null);
        }

        var roomType = new RoomType
        {
            Name = name,
            Capacity = dto.Capacity,
            PricePerNight = dto.PricePerNight,
            Description = dto.Description
        };

        _context.RoomTypes.Add(roomType);
        await _context.SaveChangesAsync();

        return (true, null, null, await GetRoomTypeAsync(roomType.Id));
    }

    public async Task<(bool Found, bool Success, string? Error, int? ErrorCode)> UpdateRoomTypeAsync(
        int id,
        RoomTypePutDto dto)
    {
        var roomType = await _context.RoomTypes.FindAsync(id);
        if (roomType == null)
        {
            return (false, false, null, null);
        }

        var name = dto.Name.Trim();

        if (await NameExistsAsync(name, id))
        {
            return (true, false, "A room type with this name already exists.",
                StatusCodes.Status409Conflict);
        }

        if (dto.Capacity < roomType.Capacity && await HasOpenBookingsAboveAsync(id, dto.Capacity))
        {
            return (true, false, "Capacity is too small for the open bookings of this room type.",
                StatusCodes.Status409Conflict);
        }

        roomType.Name = name;
        roomType.Capacity = dto.Capacity;
        roomType.PricePerNight = dto.PricePerNight;
        roomType.Description = dto.Description;

        await _context.SaveChangesAsync();
        return (true, true, null, null);
    }

    public async Task<(bool Found, bool Success, string? Error, int? ErrorCode)> DeleteRoomTypeAsync(int id)
    {
        var roomType = await _context.RoomTypes.FindAsync(id);
        if (roomType == null)
        {
            return (false, false, null, null);
        }

        if (await _context.Rooms.AnyAsync(room => room.RoomTypeId == id))
        {
            return (true, false, "Cannot delete a room type that still has rooms.",
                StatusCodes.Status409Conflict);
        }

        _context.RoomTypes.Remove(roomType);
        await _context.SaveChangesAsync();

        return (true, true, null, null);
    }

    private async Task<bool> NameExistsAsync(string name, int? excludeRoomTypeId = null) =>
        await _context.RoomTypes.AnyAsync(roomType =>
            roomType.Name == name &&
            (excludeRoomTypeId == null || roomType.Id != excludeRoomTypeId.Value));

    private async Task<bool> HasOpenBookingsAboveAsync(int roomTypeId, int capacity)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        return await _context.Bookings.AnyAsync(booking =>
            booking.Room.RoomTypeId == roomTypeId &&
            booking.NumberOfGuests > capacity &&
            booking.Status != BookingStatus.Cancelled &&
            booking.Status != BookingStatus.CheckedOut &&
            (booking.Status == BookingStatus.CheckedIn || booking.CheckOut > today));
    }

    private static IQueryable<RoomType> ApplySorting(
        IQueryable<RoomType> query,
        string? sortBy,
        bool descending)
    {
        var ordered = sortBy?.ToLowerInvariant() switch
        {
            "capacity" => descending
                ? query.OrderByDescending(roomType => roomType.Capacity)
                : query.OrderBy(roomType => roomType.Capacity),
            // SQLite has no native decimal type, so sort on a double.
            "price" => descending
                ? query.OrderByDescending(roomType => (double)roomType.PricePerNight)
                : query.OrderBy(roomType => (double)roomType.PricePerNight),
            _ => descending
                ? query.OrderByDescending(roomType => roomType.Name)
                : query.OrderBy(roomType => roomType.Name)
        };

        return ordered.ThenBy(roomType => roomType.Id);
    }

    private static IQueryable<RoomTypeGetDto> ProjectToDto(IQueryable<RoomType> query) =>
        query.Select(roomType => new RoomTypeGetDto(
            roomType.Id,
            roomType.Name,
            roomType.Capacity,
            roomType.PricePerNight,
            roomType.Description));
}