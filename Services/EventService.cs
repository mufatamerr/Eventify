/*
 * Author: Mustafa Tamer
 * Description: Business logic service for Event management. Handles CRUD operations,
 * capacity management, and event search functionality.
 */

using Eventify.Models;
using Eventify.Repositories;

namespace Eventify.Services;

public class EventService : IEventService
{
    private readonly IEventRepository _eventRepository;
    private readonly IRegistrationRepository _registrationRepository;

    public EventService(IEventRepository eventRepository, IRegistrationRepository registrationRepository)
    {
        _eventRepository = eventRepository;
        _registrationRepository = registrationRepository;
    }

    public async Task<IEnumerable<Event>> GetAllEventsAsync()
    {
        return await _eventRepository.GetAllAsync();
    }

    public async Task<Event?> GetEventByIdAsync(int id)
    {
        return await _eventRepository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<Event>> GetEventsByUserAsync(string userId)
    {
        return await _eventRepository.GetByUserIdAsync(userId);
    }

    public async Task<Event> CreateEventAsync(Event eventEntity, string userId)
    {
        eventEntity.CreatedByUserId = userId;
        eventEntity.CreatedAt = DateTime.UtcNow;
        eventEntity.RemainingSeats = eventEntity.Capacity;
        return await _eventRepository.CreateAsync(eventEntity);
    }

    public async Task<Event> UpdateEventAsync(Event eventEntity)
    {
        // Recalculate remaining seats when capacity changes
        await UpdateEventCapacityAsync(eventEntity.Id);
        return await _eventRepository.UpdateAsync(eventEntity);
    }

    public async Task DeleteEventAsync(int id)
    {
        await _eventRepository.DeleteAsync(id);
    }

    public async Task<IEnumerable<Event>> SearchEventsAsync(string? searchTerm, string? tag, string? status, DateTime? startDate, DateTime? endDate)
    {
        return await _eventRepository.SearchAsync(searchTerm, tag, status, startDate, endDate);
    }

    public async Task UpdateEventCapacityAsync(int eventId)
    {
        var eventEntity = await _eventRepository.GetByIdAsync(eventId);
        if (eventEntity != null)
        {
            var confirmedCount = await _registrationRepository.GetConfirmedCountAsync(eventId);
            eventEntity.RemainingSeats = eventEntity.Capacity - confirmedCount;
            await _eventRepository.UpdateAsync(eventEntity);
        }
    }
}

