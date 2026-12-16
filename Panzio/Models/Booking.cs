using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Panzio.Models;
public enum BookingStatus
{
    [Display(Name = "Pending")]
    Pending,    // függő
    
    [Display(Name = "Confirmed")]
    Confirmed,  // megerősített
    
    [Display(Name = "Checked In")]
    CheckedIn,  // bejelentkezett
    
    [Display(Name = "Checked Out")]
    CheckedOut, // kijelentkezett
    
    [Display(Name = "Cancelled")]
    Cancelled   // lemondott
}

public class Booking
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public int GuestId { get; set; }

    [Required]
    public int RoomId { get; set; }
    
    [Required]
    public DateOnly CheckIn { get; set; }

    [Required]
    public DateOnly CheckOut { get; set; }
    
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "NumberOfGuests must be at least 1.")]
    public int NumberOfGuests { get; set; }
    
    [Required]
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
    
    [Required]
    [Range(0, double.MaxValue, ErrorMessage = "TotalPrice cannot be negative.")]
    [Column(TypeName = "decimal(12, 2)")]
    public decimal TotalPrice { get; set; }
    
    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public Guest Guest { get; set; } = null!;
    public Room Room { get; set; } = null!;
    public Review? Review { get; set; }
}