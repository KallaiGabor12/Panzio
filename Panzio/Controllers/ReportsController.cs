using Microsoft.AspNetCore.Mvc;
using Panzio.DTOs;
using Panzio.Services;

namespace Panzio.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReportsController : ControllerBase
{
    private readonly ReportsService _reportsService;

    public ReportsController(ReportsService reportsService)
    {
        _reportsService = reportsService;
    }

    [HttpGet("room-type-occupancy")]
    public async Task<ActionResult<PagedResultDto<RoomTypeOccupancyDto>>> GetRoomTypeOccupancy(
        [FromQuery] DateOnly? periodStart,
        [FromQuery] DateOnly? periodEnd,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        if (!TryNormalizePeriod(ref periodStart, ref periodEnd, out var error))
        {
            return BadRequest(error);
        }

        var result = await _reportsService.GetRoomTypeOccupancyAsync(
            periodStart!.Value,
            periodEnd!.Value,
            page,
            pageSize);
        return Ok(result);
    }

    [HttpGet("revenue")]
    public async Task<ActionResult<RevenueReportDto>> GetRevenue(
        [FromQuery] DateOnly? periodStart,
        [FromQuery] DateOnly? periodEnd)
    {
        if (!TryNormalizePeriod(ref periodStart, ref periodEnd, out var error))
        {
            return BadRequest(error);
        }

        var result = await _reportsService.GetRevenueAsync(
            periodStart!.Value,
            periodEnd!.Value);
        return Ok(result);
    }

    [HttpGet("room-average-ratings")]
    public async Task<ActionResult<List<RoomAverageRatingDto>>> GetRoomAverageRatings()
    {
        return Ok(await _reportsService.GetRoomAverageRatingsAsync());
    }

    [HttpGet("top-guests")]
    public async Task<ActionResult<PagedResultDto<TopGuestDto>>> GetTopGuests(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        return Ok(await _reportsService.GetTopGuestsAsync(page, pageSize));
    }

    private static bool TryNormalizePeriod(
        ref DateOnly? periodStart,
        ref DateOnly? periodEnd,
        out string? error)
    {
        if (!periodStart.HasValue || !periodEnd.HasValue)
        {
            error = "Both periodStart and periodEnd are required.";
            return false;
        }

        if (periodStart.Value == periodEnd.Value)
        {
            error = "The reporting period must include at least one day.";
            return false;
        }

        if (periodStart.Value > periodEnd.Value)
        {
            (periodStart, periodEnd) = (periodEnd, periodStart);
        }

        error = null;
        return true;
    }
}
