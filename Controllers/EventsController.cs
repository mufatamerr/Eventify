/*
 * Author: Mustafa Tamer
 * Description: Controller for Event details and registration. Handles viewing event details,
 * user registration, registration confirmation, and cancellation.
 */

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Eventify.Models;
using Eventify.Models.ViewModels;
using Eventify.Services;

namespace Eventify.Controllers;

public class EventsController : Controller
{
    private readonly IEventService _eventService;
    private readonly IRegistrationService _registrationService;
    private readonly UserManager<ApplicationUser> _userManager;

    public EventsController(
        IEventService eventService,
        IRegistrationService registrationService,
        UserManager<ApplicationUser> userManager)
    {
        _eventService = eventService;
        _registrationService = registrationService;
        _userManager = userManager;
    }

    public async Task<IActionResult> Details(int id)
    {
        var eventEntity = await _eventService.GetEventByIdAsync(id);
        if (eventEntity == null)
        {
            return NotFound();
        }

        var user = await _userManager.GetUserAsync(User);
        Registration? userRegistration = null;
        if (user != null)
        {
            var registrations = await _registrationService.GetUserRegistrationsAsync(user.Id);
            userRegistration = registrations.FirstOrDefault(r => r.EventId == id && r.Status != "Cancelled");
        }

        ViewBag.UserRegistration = userRegistration;
        return View(eventEntity);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(int eventId)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return Unauthorized();
        }

        try
        {
            var registration = await _registrationService.RegisterForEventAsync(user.Id, eventId);
            return RedirectToAction("RegistrationConfirmation", new { id = registration.Id });
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Details), new { id = eventId });
        }
    }

    [Authorize]
    public async Task<IActionResult> RegistrationConfirmation(int id)
    {
        var registration = await _registrationService.GetRegistrationByIdAsync(id);
        if (registration == null)
        {
            return NotFound();
        }

        var user = await _userManager.GetUserAsync(User);
        if (registration.UserId != user?.Id)
        {
            return Unauthorized();
        }

        return View(registration);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CancelRegistration(int registrationId)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return Unauthorized();
        }

        try
        {
            var registration = await _registrationService.GetRegistrationByIdAsync(registrationId);
            if (registration == null)
            {
                return NotFound();
            }

            await _registrationService.CancelRegistrationAsync(registrationId, user.Id);
            TempData["Success"] = "Registration cancelled successfully.";
            return RedirectToAction(nameof(Details), new { id = registration.EventId });
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction("Index", "MyRegistrations");
        }
    }
}

