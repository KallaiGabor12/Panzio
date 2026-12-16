using System.ComponentModel.DataAnnotations;

namespace Panzio.DTOs;

public record GuestGetDto(
    int Id,
    
    [Required, MaxLength(100)]
    string Name,
    
    [Required, EmailAddress]
    string Email,
    
    [MaxLength(30)]
    string? Phone,
    
    DateTime RegisteredAt
);

public record GuestPostDto(
    [Required, MaxLength(100)]
    string Name,
    
    [Required, EmailAddress]
    string Email,
    
    [MaxLength(30)]
    string? Phone
);

public record GuestPutDto(
    [Required, MaxLength(100)]
    string Name,
    
    [Required, EmailAddress]
    string Email,
    
    [MaxLength(30)]
    string? Phone
);