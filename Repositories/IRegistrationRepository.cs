using Eventify.Models;

namespace Eventify.Repositories;

public interface IRegistrationRepository
{
    Task<IEnumerable<Registration>> GetByUserIdAsync(string userId);
    Task<IEnumerable<Registration>> GetByEventIdAsync(int eventId);
    Task<Registration?> GetByIdAsync(int id);
    Task<Registration?> GetByUserAndEventAsync(string userId, int eventId);
    Task<Registration> CreateAsync(Registration registration);
    Task<Registration> UpdateAsync(Registration registration);
    Task DeleteAsync(int id);
    Task<int> GetConfirmedCountAsync(int eventId);
    Task<int> GetWaitlistedCountAsync(int eventId);
    Task<Registration?> GetEarliestWaitlistedAsync(int eventId);
}

