using System.ComponentModel.DataAnnotations;
using Panzio.Models;

namespace Panzio.DTOs;

public record BookingGetDto(
    int Id,
    
    int GuestId,
    
    string GuestName,
    
    int RoomId,
    
    string RoomNumber,
    
    string RoomTypeName,
    
    DateOnly CheckIn,
    
    DateOnly CheckOut,
    
    int NumberOfGuests,
    
    BookingStatus Status,
    
    decimal TotalPrice,
    
    DateTime CreatedAt
);

public record BookingPostDto(
    [Range(1, int.MaxValue)] 
    int GuestId,
    
    [Range(1, int.MaxValue)] 
    int RoomId,
    
    DateOnly CheckIn,
    
    DateOnly CheckOut,
    
    [Range(1, int.MaxValue)] 
    int NumberOfGuests
);

public record BookingPutDto(
    [Range(1, int.MaxValue)] 
    int GuestId,

    [Range(1, int.MaxValue)] 
    int RoomId,

    DateOnly CheckIn,

    DateOnly CheckOut,
    [Range(1, int.MaxValue)] 
    int NumberOfGuests
);

public record UpdateBookingStatusDto(
    BookingStatus Status
);