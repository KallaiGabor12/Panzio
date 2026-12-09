using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Panzio.Models;

public class RoomType
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Range(1, 10)]
    public int Capacity { get; set; }

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "PricePerNight must be positive.")]
    [Column(TypeName = "decimal(10, 2)")]
    public decimal PricePerNight { get; set; }

    public string? Description { get; set; }
    
    public ICollection<Room> Rooms { get; set; } = new List<Room>();
}