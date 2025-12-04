using Eventify.Models;

namespace Eventify.Models.ViewModels;

public class EventSearchViewModel
{
    public string? SearchTerm { get; set; }
    public string? Tag { get; set; }
    public string? Status { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public List<Event> Events { get; set; } = new();
}

