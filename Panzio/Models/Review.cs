using System.ComponentModel.DataAnnotations;

namespace Panzio.Models;

public class Review
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public int BookingId { get; set; }
    
    [Required]
    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
    public int Rating { get; set; }
    
    [MaxLength(2000)]
    public string? Comment { get; set; }
    
    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation property
    public Booking Booking { get; set; } = null!;
}