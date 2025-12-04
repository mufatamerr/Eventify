/*
 * Author: Mustafa Tamer
 * Description: Data access repository for Events. Provides database operations for event entities
 * including CRUD operations and search functionality.
 */

using Microsoft.EntityFrameworkCore;
using Eventify.Data;
using Eventify.Models;

namespace Eventify.Repositories;

public class EventRepository : IEventRepository
{
    private readonly ApplicationDbContext _context;

    public EventRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Event>> GetAllAsync()
    {
        return await _context.Events
            .Include(e => e.CreatedByUser)
            .OrderByDescending(e => e.Date)
            .ToListAsync();
    }

    public async Task<Event?> GetByIdAsync(int id)
    {
        return await _context.Events
            .Include(e => e.CreatedByUser)
            .Include(e => e.Registrations)
                .ThenInclude(r => r.User)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<IEnumerable<Event>> GetByUserIdAsync(string userId)
    {
        return await _context.Events
            .Include(e => e.CreatedByUser)
            .Where(e => e.CreatedByUserId == userId)
            .OrderByDescending(e => e.Date)
            .ToListAsync();
    }

    public async Task<Event> CreateAsync(Event eventEntity)
    {
        eventEntity.RemainingSeats = eventEntity.Capacity;
        _context.Events.Add(eventEntity);
        await _context.SaveChangesAsync();
        return eventEntity;
    }

    public async Task<Event> UpdateAsync(Event eventEntity)
    {
        _context.Events.Update(eventEntity);
        await _context.SaveChangesAsync();
        return eventEntity;
    }

    public async Task DeleteAsync(int id)
    {
        var eventEntity = await _context.Events.FindAsync(id);
        if (eventEntity != null)
        {
            _context.Events.Remove(eventEntity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Event>> SearchAsync(string? searchTerm, string? tag, string? status, DateTime? startDate, DateTime? endDate)
    {
        var query = _context.Events
            .Include(e => e.CreatedByUser)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(e => 
                e.Title.Contains(searchTerm) || 
                (e.Description != null && e.Description.Contains(searchTerm)) ||
                (e.Location != null && e.Location.Contains(searchTerm)));
        }

        if (!string.IsNullOrWhiteSpace(tag))
        {
            query = query.Where(e => e.Tags != null && e.Tags.Contains(tag));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(e => e.Status == status);
        }

        if (startDate.HasValue)
        {
            query = query.Where(e => e.Date >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(e => e.Date <= endDate.Value);
        }

        return await query.OrderByDescending(e => e.Date).ToListAsync();
    }
}

