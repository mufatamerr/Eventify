/*
 * Author: Mustafa Tamer
 * Description: Controller for Home page and Event Catalog. Handles event browsing,
 * search, and filtering functionality.
 */

using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Eventify.Models;
using Eventify.Models.ViewModels;
using Eventify.Services;

namespace Eventify.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IEventService _eventService;

    public HomeController(ILogger<HomeController> logger, IEventService eventService)
    {
        _logger = logger;
        _eventService = eventService;
    }

    public async Task<IActionResult> Index(EventSearchViewModel? model)
    {
        if (model == null)
        {
            model = new EventSearchViewModel();
        }

        var events = await _eventService.SearchEventsAsync(
            model.SearchTerm,
            model.Tag,
            model.Status,
            model.StartDate,
            model.EndDate
        );

        model.Events = events.ToList();
        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
