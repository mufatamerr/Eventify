using Eventify.Models;

namespace Eventify.Repositories;

public interface IEventRepository
{
    Task<IEnumerable<Event>> GetAllAsync();
    Task<Event?> GetByIdAsync(int id);
    Task<IEnumerable<Event>> GetByUserIdAsync(string userId);
    Task<Event> CreateAsync(Event eventEntity);
    Task<Event> UpdateAsync(Event eventEntity);
    Task DeleteAsync(int id);
    Task<IEnumerable<Event>> SearchAsync(string? searchTerm, string? tag, string? status, DateTime? startDate, DateTime? endDate);
}

