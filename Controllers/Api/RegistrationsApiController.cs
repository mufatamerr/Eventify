/*
 * Author: Mustafa Tamer
 * Description: Web API controller for Registrations. Provides JSON endpoints for registration data.
 */

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Eventify.Models;
using Eventify.Services;

namespace Eventify.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RegistrationsApiController : ControllerBase
{
    private readonly IRegistrationService _registrationService;
    private readonly UserManager<ApplicationUser> _userManager;

    public RegistrationsApiController(
        IRegistrationService registrationService,
        UserManager<ApplicationUser> userManager)
    {
        _registrationService = registrationService;
        _userManager = userManager;
    }

    /// <summary>
    /// Gets all registrations for the current user as JSON
    /// </summary>
    [HttpGet("my")]
    public async Task<ActionResult<IEnumerable<Registration>>> GetMyRegistrations()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return Unauthorized();
        }

        var registrations = await _registrationService.GetUserRegistrationsAsync(user.Id);
        return Ok(registrations);
    }

    /// <summary>
    /// Gets registrations for a specific event as JSON
    /// </summary>
    [HttpGet("event/{eventId}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<Registration>>> GetEventRegistrations(int eventId)
    {
        var registrations = await _registrationService.GetEventRegistrationsAsync(eventId);
        return Ok(registrations);
    }

    /// <summary>
    /// Gets a specific registration by ID as JSON
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Registration>> GetRegistration(int id)
    {
        var registration = await _registrationService.GetRegistrationByIdAsync(id);
        if (registration == null)
        {
            return NotFound();
        }

        var user = await _userManager.GetUserAsync(User);
        if (registration.UserId != user?.Id && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        return Ok(registration);
    }
}

