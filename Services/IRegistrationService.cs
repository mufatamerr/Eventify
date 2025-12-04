using Eventify.Models;

namespace Eventify.Services;

public interface IRegistrationService
{
    Task<IEnumerable<Registration>> GetUserRegistrationsAsync(string userId);
    Task<Registration?> GetRegistrationByIdAsync(int id);
    Task<Registration> RegisterForEventAsync(string userId, int eventId);
    Task CancelRegistrationAsync(int registrationId, string userId);
    Task PromoteFromWaitlistAsync(int eventId, int registrationId);
    Task<IEnumerable<Registration>> GetEventRegistrationsAsync(int eventId);
}

