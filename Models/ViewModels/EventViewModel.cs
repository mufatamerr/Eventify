using System.ComponentModel.DataAnnotations;

namespace Eventify.Models.ViewModels;

public class EventViewModel
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(200)]
    [Display(Name = "Event Name")]
    public string Title { get; set; } = string.Empty;
    
    [StringLength(2000)]
    public string? Description { get; set; }
    
    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Date")]
    public DateTime Date { get; set; }
    
    [Required]
    [DataType(DataType.Time)]
    [Display(Name = "Start Time")]
    public TimeSpan StartTime { get; set; }
    
    [Required]
    [DataType(DataType.Time)]
    [Display(Name = "End Time")]
    public TimeSpan EndTime { get; set; }
    
    [StringLength(200)]
    public string? Location { get; set; }
    
    [Required]
    [Range(1, int.MaxValue)]
    public int Capacity { get; set; }
    
    [StringLength(50)]
    public string Status { get; set; } = "Active";
    
    [StringLength(500)]
    [Display(Name = "Tags (comma-separated)")]
    public string? Tags { get; set; }
}

