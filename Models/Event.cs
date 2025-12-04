using System.ComponentModel.DataAnnotations;

namespace Eventify.Models;

public class Event
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;
    
    [StringLength(2000)]
    public string? Description { get; set; }
    
    [Required]
    [DataType(DataType.Date)]
    public DateTime Date { get; set; }
    
    [Required]
    [DataType(DataType.Time)]
    public TimeSpan StartTime { get; set; }
    
    [Required]
    [DataType(DataType.Time)]
    public TimeSpan EndTime { get; set; }
    
    [StringLength(200)]
    public string? Location { get; set; }
    
    [Required]
    [Range(1, int.MaxValue)]
    public int Capacity { get; set; }
    
    public int RemainingSeats { get; set; }
    
    [Required]
    [StringLength(50)]
    public string Status { get; set; } = "Active"; // Active, Archived, Cancelled, Draft
    
    [StringLength(500)]
    public string? Tags { get; set; } // Comma-separated tags
    
    [Required]
    public string CreatedByUserId { get; set; } = string.Empty;
    
    public ApplicationUser? CreatedByUser { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
}

