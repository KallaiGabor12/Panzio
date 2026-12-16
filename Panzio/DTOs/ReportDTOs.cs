namespace Panzio.DTOs;

public record RoomTypeOccupancyDto(
    int RoomTypeId,
    string RoomTypeName,
    int ActiveRoomCount,
    int OccupiedRoomCount,
    double OccupancyPercentage
);

public record RevenueReportDto(
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    int BookingCount,
    decimal TotalRevenue
);

public record RoomAverageRatingDto(
    int RoomId,
    int RoomNumber,
    string RoomTypeName,
    int ReviewCount,
    double? AverageRating
);

public record TopGuestDto(
    int GuestId,
    string GuestName,
    int BookingCount
);
