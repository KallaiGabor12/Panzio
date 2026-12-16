using Microsoft.EntityFrameworkCore;
using Panzio.Data;
using Panzio.DTOs;
using Panzio.Extensions;
using Panzio.Models;

namespace Panzio.Services;

public class GuestService
{
    private readonly HotelDbContext _context;

    public GuestService(HotelDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResultDto<GuestGetDto>> GetGuestsAsync(int page = 1, int pageSize = 10)
    {
        return await _context.Guests
            .AsNoTracking()
            .OrderBy(guest => guest.Id)
            .Select(guest => new GuestGetDto(
                guest.Id,
                guest.Name,
                guest.Email,
                guest.Phone,
                guest.RegisteredAt
            ))
            .ToPagedResultAsync(page, pageSize);
    }

    public async Task<GuestGetDto?> GetGuestAsync(int id)
    {
        return await _context.Guests
            .AsNoTracking()
            .Where(guest => guest.Id == id)
            .Select(guest => new GuestGetDto(
                guest.Id,
                guest.Name,
                guest.Email,
                guest.Phone,
                guest.RegisteredAt
            ))
            .FirstOrDefaultAsync();
    }

    public async Task<(GuestGetDto? Guest, int? ErrorCode, string? Error)> CreateGuestAsync(
        GuestPostDto dto)
    {
        if (await EmailExistsAsync(dto.Email))
        {
            return (null, StatusCodes.Status409Conflict, "A guest with this email address already exists.");
        }

        var guest = new Guest
        {
            Name = dto.Name,
            Email = dto.Email,
            Phone = dto.Phone,
            RegisteredAt = DateTime.UtcNow
        };

        _context.Guests.Add(guest);
        await _context.SaveChangesAsync();

        return (await GetGuestAsync(guest.Id), null, null);
    }

    public async Task<(bool Found, int? ErrorCode, string? Error)> UpdateGuestAsync(
        int id,
        GuestPutDto dto)
    {
        var guest = await _context.Guests.FindAsync(id);
        if (guest == null)
        {
            return (false, null, null);
        }

        if (await EmailExistsAsync(dto.Email, id))
        {
            return (true, StatusCodes.Status409Conflict, "A guest with this email address already exists.");
        }

        guest.Name = dto.Name;
        guest.Email = dto.Email;
        guest.Phone = dto.Phone;

        await _context.SaveChangesAsync();
        return (true, null, null);
    }

    public async Task<(bool Found, int? ErrorCode, string? Error)> DeleteGuestAsync(int id)
    {
        var guest = await _context.Guests.FindAsync(id);
        if (guest == null)
        {
            return (false, null, null);
        }

        if (await _context.Bookings.AnyAsync(booking => booking.GuestId == id))
        {
            return (true, StatusCodes.Status409Conflict, "Cannot delete a guest with existing bookings.");
        }

        _context.Guests.Remove(guest);
        await _context.SaveChangesAsync();

        return (true, null, null);
    }

    private async Task<bool> EmailExistsAsync(string email, int? excludeGuestId = null)
    {
        return await _context.Guests.AnyAsync(guest =>
            guest.Email == email &&
            (excludeGuestId == null || guest.Id != excludeGuestId.Value));
    }
}
