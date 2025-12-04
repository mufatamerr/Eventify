/*
 * Author: Mustafa Tamer
 * Description: Data access repository for Registrations. Provides database operations for
 * registration entities including queries for confirmed/waitlisted counts and earliest waitlist retrieval.
 */

using Microsoft.EntityFrameworkCore;
using Eventify.Data;
using Eventify.Models;

namespace Eventify.Repositories;

public class RegistrationRepository : IRegistrationRepository
{
    private readonly ApplicationDbContext _context;

    public RegistrationRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Registration>> GetByUserIdAsync(string userId)
    {
        return await _context.Registrations
            .Include(r => r.Event)
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Registration>> GetByEventIdAsync(int eventId)
    {
        return await _context.Registrations
            .Include(r => r.User)
            .Where(r => r.EventId == eventId)
            .OrderBy(r => r.Status == "Confirmed" ? 0 : 1)
            .ThenBy(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<Registration?> GetByIdAsync(int id)
    {
        return await _context.Registrations
            .Include(r => r.Event)
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<Registration?> GetByUserAndEventAsync(string userId, int eventId)
    {
        return await _context.Registrations
            .Include(r => r.Event)
            .FirstOrDefaultAsync(r => r.UserId == userId && r.EventId == eventId);
    }

    public async Task<Registration> CreateAsync(Registration registration)
    {
        _context.Registrations.Add(registration);
        await _context.SaveChangesAsync();
        return registration;
    }

    public async Task<Registration> UpdateAsync(Registration registration)
    {
        _context.Registrations.Update(registration);
        await _context.SaveChangesAsync();
        return registration;
    }

    public async Task DeleteAsync(int id)
    {
        var registration = await _context.Registrations.FindAsync(id);
        if (registration != null)
        {
            _context.Registrations.Remove(registration);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<int> GetConfirmedCountAsync(int eventId)
    {
        return await _context.Registrations
            .CountAsync(r => r.EventId == eventId && r.Status == "Confirmed");
    }

    public async Task<int> GetWaitlistedCountAsync(int eventId)
    {
        return await _context.Registrations
            .CountAsync(r => r.EventId == eventId && r.Status == "Waitlisted");
    }

    public async Task<Registration?> GetEarliestWaitlistedAsync(int eventId)
    {
        return await _context.Registrations
            .Include(r => r.User)
            .Where(r => r.EventId == eventId && r.Status == "Waitlisted")
            .OrderBy(r => r.CreatedAt)
            .FirstOrDefaultAsync();
    }
}

