/*
 * Author: Mustafa Tamer
 * Description: Web API controller for Events. Provides JSON endpoints for event data.
 */

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Eventify.Models;
using Eventify.Services;

namespace Eventify.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class EventsApiController : ControllerBase
{
    private readonly IEventService _eventService;

    public EventsApiController(IEventService eventService)
    {
        _eventService = eventService;
    }

    /// <summary>
    /// Gets all events as JSON
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Event>>> GetEvents()
    {
        var events = await _eventService.GetAllEventsAsync();
        return Ok(events);
    }

    /// <summary>
    /// Gets a specific event by ID as JSON
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Event>> GetEvent(int id)
    {
        var eventEntity = await _eventService.GetEventByIdAsync(id);
        if (eventEntity == null)
        {
            return NotFound();
        }
        return Ok(eventEntity);
    }

    /// <summary>
    /// Searches events with filters and returns JSON
    /// </summary>
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<Event>>> SearchEvents(
        [FromQuery] string? searchTerm,
        [FromQuery] string? tag,
        [FromQuery] string? status,
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate)
    {
        var events = await _eventService.SearchEventsAsync(searchTerm, tag, status, startDate, endDate);
        return Ok(events);
    }
}

