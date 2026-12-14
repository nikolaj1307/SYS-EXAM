using EventService.Service;
using Microsoft.AspNetCore.Mvc;
using SharedModels.Event;

namespace EventService.Controllers;

[ApiController]
[Route("[controller]")]
public class EventServiceController(IEventService eventService) : ControllerBase
{
    [HttpPost("createEvent", Name = "CreateEvent")]
    public async Task<ActionResult<ResponseEventDto>> CreateEvent([FromBody] CreateEventDto createEventDto)
    {
        var newEvent = await eventService.CreateEvent(createEventDto);
        
        return Ok(newEvent);
    }

    [HttpGet("getEventById/{eventId}", Name = "GetEventById")]
    public async Task<ActionResult<ResponseEventDto>> GetEventById(string eventId)
    {
        var fetchedEvent = await eventService.GetEventById(eventId);
        
        return Ok(fetchedEvent);
    }

    [HttpGet("getAllEvents", Name = "GetAllEvents")]
    public async Task<ActionResult<List<ResponseEventDto>>> GetAllEvents()
    {
        var events = await eventService.GetAllEvents();
        
        return Ok(events);
    }

    [HttpPut("updateEvent", Name = "UpdateEvent")]
    public async Task<ActionResult<ResponseEventDto>> UpdateEvent([FromBody] UpdateEventDto updateEventDto)
    {
        var updatedEvent = await eventService.UpdateEvent(updateEventDto);
        
        return Ok(updatedEvent);
    }

    [HttpDelete("deleteEvent/{eventId}", Name = "DeleteEvent")]
    public async Task<IActionResult> DeleteEvent(string eventId)
    {
       await eventService.DeleteEvent(eventId);
        
        return Ok("Event deleted successfully");
    }
}