using System.ComponentModel.DataAnnotations;

namespace Panzio.DTOs;

public record ReviewGetDto(
    int Id,
    
    int BookingId,
    
    int Rating,

    string? Comment,

    DateTime CreatedAt
);

public record ReviewPostDto(
    [Range(1, int.MaxValue)]
    int BookingId,
    
    [Required]
    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
    int Rating,
    
    [MaxLength(2000)]
    string? Comment
);

public record ReviewPutDto(
    [Required]
    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
    int Rating,
    
    [MaxLength(2000)]
    string? Comment
);