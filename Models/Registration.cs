using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Eventify.Models;

public class Registration
{
    public int Id { get; set; }
    
    [Required]
    public int EventId { get; set; }
    
    [ForeignKey("EventId")]
    public Event? Event { get; set; }
    
    [Required]
    public string UserId { get; set; } = string.Empty;
    
    [ForeignKey("UserId")]
    public ApplicationUser? User { get; set; }
    
    [Required]
    [StringLength(50)]
    public string Status { get; set; } = "Confirmed"; // Confirmed, Waitlisted, Cancelled
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

