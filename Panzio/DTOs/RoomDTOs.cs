using System.ComponentModel.DataAnnotations;

namespace Panzio.DTOs;

public record RoomGetDto(
    int Id,
    
    int Number,
    
    int Floor,
    
    int RoomTypeId,
    
    bool IsAvailable
);

public record RoomPostDto(
    [Required]
    int Number,
    
    [Required]
    int Floor,
    
    [Required]
    int RoomTypeId,
    
    [Required]
    bool IsAvailable
);

public record RoomPutDto(
    [Required]
    int Number,
    
    [Required]
    int Floor,
    
    [Required]
    int RoomTypeId,
    
    [Required]
    bool IsAvailable
);