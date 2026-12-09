using System.ComponentModel.DataAnnotations;

namespace Panzio.Models;

public class Guest
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    [MaxLength(30)]
    public string? Phone { get; set; }
    
    [Required]
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}