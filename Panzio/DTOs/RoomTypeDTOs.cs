using System.ComponentModel.DataAnnotations;

namespace Panzio.DTOs;

public record RoomTypeGetDto(
    int Id,
    
    string Name,
    
    int Capacity,
    
    decimal PricePerNight,
    
    string? Description
);

public record RoomTypePostDto(
    [Required]
    [MaxLength(50)]
    string Name,
    
    [Required]
    [Range(1, 10)]
    int Capacity,
    
    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "PricePerNight must be positive.")]
    decimal PricePerNight,
    
    string? Description
);

public record RoomTypePutDto(
    [Required]
    [MaxLength(50)]
    string Name,
    
    [Required]
    [Range(1, 10)]
    int Capacity,
    
    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "PricePerNight must be positive.")]
    decimal PricePerNight,
        
    string? Description
);