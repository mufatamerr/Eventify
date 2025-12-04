/*
 * Author: Mustafa Tamer
 * Description: Business logic service for Registration management. Handles user registrations,
 * waitlist logic, automatic promotion from waitlist, and registration cancellation.
 */

using Eventify.Models;
using Eventify.Repositories;

namespace Eventify.Services;

public class RegistrationService : IRegistrationService
{
    private readonly IRegistrationRepository _registrationRepository;
    private readonly IEventRepository _eventRepository;
    private readonly IEventService _eventService;

    public RegistrationService(
        IRegistrationRepository registrationRepository,
        IEventRepository eventRepository,
        IEventService eventService)
    {
        _registrationRepository = registrationRepository;
        _eventRepository = eventRepository;
        _eventService = eventService;
    }

    public async Task<IEnumerable<Registration>> GetUserRegistrationsAsync(string userId)
    {
        return await _registrationRepository.GetByUserIdAsync(userId);
    }

    public async Task<Registration?> GetRegistrationByIdAsync(int id)
    {
        return await _registrationRepository.GetByIdAsync(id);
    }

    public async Task<Registration> RegisterForEventAsync(string userId, int eventId)
    {
        // Check if user is already registered
        var existingRegistration = await _registrationRepository.GetByUserAndEventAsync(userId, eventId);
        if (existingRegistration != null && existingRegistration.Status != "Cancelled")
        {
            throw new InvalidOperationException("User is already registered for this event.");
        }

        var eventEntity = await _eventRepository.GetByIdAsync(eventId);
        if (eventEntity == null)
        {
            throw new InvalidOperationException("Event not found.");
        }

        if (eventEntity.Status != "Active")
        {
            throw new InvalidOperationException("Event is not available for registration.");
        }

        var confirmedCount = await _registrationRepository.GetConfirmedCountAsync(eventId);
        var status = confirmedCount < eventEntity.Capacity ? "Confirmed" : "Waitlisted";

        Registration registration;
        if (existingRegistration != null && existingRegistration.Status == "Cancelled")
        {
            // Reuse cancelled registration
            existingRegistration.Status = status;
            existingRegistration.CreatedAt = DateTime.UtcNow;
            registration = await _registrationRepository.UpdateAsync(existingRegistration);
        }
        else
        {
            registration = new Registration
            {
                UserId = userId,
                EventId = eventId,
                Status = status,
                CreatedAt = DateTime.UtcNow
            };
            registration = await _registrationRepository.CreateAsync(registration);
        }

        // Update event remaining seats
        await _eventService.UpdateEventCapacityAsync(eventId);

        return registration;
    }

    public async Task CancelRegistrationAsync(int registrationId, string userId)
    {
        var registration = await _registrationRepository.GetByIdAsync(registrationId);
        if (registration == null)
        {
            throw new InvalidOperationException("Registration not found.");
        }

        if (registration.UserId != userId)
        {
            throw new UnauthorizedAccessException("You can only cancel your own registrations.");
        }

        if (registration.Status == "Cancelled")
        {
            throw new InvalidOperationException("Registration is already cancelled.");
        }

        var wasConfirmed = registration.Status == "Confirmed";
        registration.Status = "Cancelled";
        await _registrationRepository.UpdateAsync(registration);

        // If a confirmed registration was cancelled, promote from waitlist
        if (wasConfirmed)
        {
            var waitlisted = await _registrationRepository.GetEarliestWaitlistedAsync(registration.EventId);
            if (waitlisted != null)
            {
                waitlisted.Status = "Confirmed";
                await _registrationRepository.UpdateAsync(waitlisted);
            }
        }

        // Update event remaining seats
        await _eventService.UpdateEventCapacityAsync(registration.EventId);
    }

    public async Task PromoteFromWaitlistAsync(int eventId, int registrationId)
    {
        var registration = await _registrationRepository.GetByIdAsync(registrationId);
        if (registration == null || registration.EventId != eventId)
        {
            throw new InvalidOperationException("Registration not found.");
        }

        if (registration.Status != "Waitlisted")
        {
            throw new InvalidOperationException("Registration is not waitlisted.");
        }

        var eventEntity = await _eventRepository.GetByIdAsync(eventId);
        if (eventEntity == null)
        {
            throw new InvalidOperationException("Event not found.");
        }

        var confirmedCount = await _registrationRepository.GetConfirmedCountAsync(eventId);
        if (confirmedCount >= eventEntity.Capacity)
        {
            throw new InvalidOperationException("Event is at capacity. Cannot promote from waitlist.");
        }

        registration.Status = "Confirmed";
        await _registrationRepository.UpdateAsync(registration);
        await _eventService.UpdateEventCapacityAsync(eventId);
    }

    public async Task<IEnumerable<Registration>> GetEventRegistrationsAsync(int eventId)
    {
        return await _registrationRepository.GetByEventIdAsync(eventId);
    }
}

