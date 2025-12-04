using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Eventify.Models;
using Eventify.Services;

namespace Eventify.Controllers;

[Authorize]
public class MyRegistrationsController : Controller
{
    private readonly IRegistrationService _registrationService;
    private readonly UserManager<ApplicationUser> _userManager;

    public MyRegistrationsController(
        IRegistrationService registrationService,
        UserManager<ApplicationUser> userManager)
    {
        _registrationService = registrationService;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return Unauthorized();
        }

        var registrations = await _registrationService.GetUserRegistrationsAsync(user.Id);
        return View(registrations.Where(r => r.Status != "Cancelled").ToList());
    }
}

