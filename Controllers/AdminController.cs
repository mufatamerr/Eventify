/*
 * Author: Mustafa Tamer
 * Description: Controller for Admin functionality. Handles admin dashboard, event management,
 * attendee management, waitlist promotion, and CSV export.
 */

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Eventify.Models;
using Eventify.Models.ViewModels;
using Eventify.Services;
using Eventify.Repositories;
using System.Text;

namespace Eventify.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IEventService _eventService;
    private readonly IRegistrationService _registrationService;
    private readonly IRegistrationRepository _registrationRepository;

    public AdminController(
        IEventService eventService,
        IRegistrationService registrationService,
        IRegistrationRepository registrationRepository)
    {
        _eventService = eventService;
        _registrationService = registrationService;
        _registrationRepository = registrationRepository;
    }

    public async Task<IActionResult> Dashboard(DateTime? startDate, DateTime? endDate)
    {
        var allEvents = await _eventService.GetAllEventsAsync();
        var events = allEvents.ToList();

        // Get all registrations for all events
        var allRegs = new List<Registration>();
        foreach (var evt in events)
        {
            var regs = await _registrationRepository.GetByEventIdAsync(evt.Id);
            allRegs.AddRange(regs);
        }

        // Filter by date range if provided
        if (startDate.HasValue)
        {
            events = events.Where(e => e.Date >= startDate.Value).ToList();
        }
        if (endDate.HasValue)
        {
            events = events.Where(e => e.Date <= endDate.Value).ToList();
        }

        var filteredRegs = allRegs.Where(r => 
            (!startDate.HasValue || r.Event?.Date >= startDate.Value) &&
            (!endDate.HasValue || r.Event?.Date <= endDate.Value)
        ).ToList();

        ViewBag.TotalEvents = events.Count;
        ViewBag.TotalRegistrations = filteredRegs.Count(r => r.Status == "Confirmed");
        ViewBag.WaitlistedUsers = filteredRegs.Count(r => r.Status == "Waitlisted");
        ViewBag.StartDate = startDate;
        ViewBag.EndDate = endDate;
        ViewBag.Events = events;

        return View();
    }

    public async Task<IActionResult> ManageEvents()
    {
        var events = await _eventService.GetAllEventsAsync();
        return View(events);
    }

    public IActionResult CreateEvent()
    {
        return View(new EventViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateEvent(EventViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var userManager = HttpContext.RequestServices.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await userManager.GetUserAsync(User);

        if (user == null)
        {
            return Unauthorized();
        }

        var eventEntity = new Event
        {
            Title = model.Title,
            Description = model.Description,
            Date = model.Date,
            StartTime = model.StartTime,
            EndTime = model.EndTime,
            Location = model.Location,
            Capacity = model.Capacity,
            Status = model.Status,
            Tags = model.Tags
        };

        await _eventService.CreateEventAsync(eventEntity, user.Id);
        TempData["Success"] = "Event created successfully.";
        return RedirectToAction(nameof(ManageEvents));
    }

    public async Task<IActionResult> EditEvent(int id)
    {
        var eventEntity = await _eventService.GetEventByIdAsync(id);
        if (eventEntity == null)
        {
            return NotFound();
        }

        var model = new EventViewModel
        {
            Id = eventEntity.Id,
            Title = eventEntity.Title,
            Description = eventEntity.Description,
            Date = eventEntity.Date,
            StartTime = eventEntity.StartTime,
            EndTime = eventEntity.EndTime,
            Location = eventEntity.Location,
            Capacity = eventEntity.Capacity,
            Status = eventEntity.Status,
            Tags = eventEntity.Tags
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditEvent(int id, EventViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var eventEntity = await _eventService.GetEventByIdAsync(id);
        if (eventEntity == null)
        {
            return NotFound();
        }

        eventEntity.Title = model.Title;
        eventEntity.Description = model.Description;
        eventEntity.Date = model.Date;
        eventEntity.StartTime = model.StartTime;
        eventEntity.EndTime = model.EndTime;
        eventEntity.Location = model.Location;
        eventEntity.Capacity = model.Capacity;
        eventEntity.Status = model.Status;
        eventEntity.Tags = model.Tags;

        await _eventService.UpdateEventAsync(eventEntity);
        TempData["Success"] = "Event updated successfully.";
        return RedirectToAction(nameof(ManageEvents));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteEvent(int id)
    {
        await _eventService.DeleteEventAsync(id);
        TempData["Success"] = "Event deleted successfully.";
        return RedirectToAction(nameof(ManageEvents));
    }

    public async Task<IActionResult> Attendees(int id)
    {
        var eventEntity = await _eventService.GetEventByIdAsync(id);
        if (eventEntity == null)
        {
            return NotFound();
        }

        var registrations = await _registrationService.GetEventRegistrationsAsync(id);
        ViewBag.Event = eventEntity;
        return View(registrations);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PromoteFromWaitlist(int eventId, int registrationId)
    {
        try
        {
            await _registrationService.PromoteFromWaitlistAsync(eventId, registrationId);
            TempData["Success"] = "User promoted from waitlist successfully.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Attendees), new { id = eventId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveAttendee(int eventId, int registrationId)
    {
        var registration = await _registrationService.GetRegistrationByIdAsync(registrationId);
        if (registration != null && registration.EventId == eventId)
        {
            await _registrationRepository.DeleteAsync(registrationId);
            TempData["Success"] = "Attendee removed successfully.";
        }

        return RedirectToAction(nameof(Attendees), new { id = eventId });
    }

    public async Task<IActionResult> ExportAttendeesCsv(int eventId)
    {
        var eventEntity = await _eventService.GetEventByIdAsync(eventId);
        if (eventEntity == null)
        {
            return NotFound();
        }

        var registrations = await _registrationService.GetEventRegistrationsAsync(eventId);
        var confirmedRegistrations = registrations.Where(r => r.Status == "Confirmed").ToList();

        var csv = new StringBuilder();
        csv.AppendLine("Name,Email,Status,Registered At");

        foreach (var reg in confirmedRegistrations)
        {
            csv.AppendLine($"{reg.User?.Name ?? "N/A"},{reg.User?.Email ?? "N/A"},{reg.Status},{reg.CreatedAt:yyyy-MM-dd HH:mm:ss}");
        }

        var bytes = Encoding.UTF8.GetBytes(csv.ToString());
        return File(bytes, "text/csv", $"{eventEntity.Title}_attendees.csv");
    }
}

