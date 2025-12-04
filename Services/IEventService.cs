using Eventify.Models;

namespace Eventify.Services;

public interface IEventService
{
    Task<IEnumerable<Event>> GetAllEventsAsync();
    Task<Event?> GetEventByIdAsync(int id);
    Task<IEnumerable<Event>> GetEventsByUserAsync(string userId);
    Task<Event> CreateEventAsync(Event eventEntity, string userId);
    Task<Event> UpdateEventAsync(Event eventEntity);
    Task DeleteEventAsync(int id);
    Task<IEnumerable<Event>> SearchEventsAsync(string? searchTerm, string? tag, string? status, DateTime? startDate, DateTime? endDate);
    Task UpdateEventCapacityAsync(int eventId);
}

