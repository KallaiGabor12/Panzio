using System.ComponentModel.DataAnnotations;

namespace Panzio.Models;

public class Room
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public string Number { get; set; } = string.Empty;
    
    [Required]
    public int Floor { get; set; }
    
    [Required]
    public int RoomTypeId { get; set; }
    
    [Required]
    public bool IsAvailable { get; set; } = true;
    
    // Navigation properties
    public RoomType RoomType { get; set; } = null!;
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}