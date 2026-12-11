using EventService.Repository.Interfaces;
using Models;
using SharedModels.Event;

namespace EventService.Service;


public class EventService(IEventRepository eventRepository) : IEventService
{
    public async Task<ResponseEventDto> CreateEvent(CreateEventDto createEventDto)
    {
       var newEvent = new Event
        {
            Id = Guid.NewGuid().ToString(),
            Title = createEventDto.Title,
            Description = createEventDto.Description,
            StartTime = createEventDto.StartTime,
            EndTime = createEventDto.EndTime,
            VenueId = createEventDto.VenueId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var createdEvent = await eventRepository.CreateEvent(newEvent);

        return new ResponseEventDto()
        {
            Id = createdEvent.Id,
            Title = createdEvent.Title,
            Description = createdEvent.Description,
            StartTime = createdEvent.StartTime,
            EndTime = createdEvent.EndTime,
            VenueId = createdEvent.VenueId,
            CreatedAt = createdEvent.CreatedAt,
            UpdatedAt = createdEvent.UpdatedAt
        };
    }

    public async Task<ResponseEventDto> GetEventById(string eventId)
    {
        var fetchedEvent = await eventRepository.GetEventById(eventId);
        
        if (fetchedEvent == null)
        {
            throw new Exception($"Event with ID {eventId} not found.");
        }
        
        return new ResponseEventDto()
        {
            Id = fetchedEvent.Id,
            Title = fetchedEvent.Title,
            Description = fetchedEvent.Description,
            StartTime = fetchedEvent.StartTime,
            EndTime = fetchedEvent.EndTime,
            VenueId = fetchedEvent.VenueId,
            CreatedAt = fetchedEvent.CreatedAt,
            UpdatedAt = fetchedEvent.UpdatedAt
        };
    }

    public async Task<List<ResponseEventDto>> GetAllEvents()
    {
        var events = await eventRepository.GetAllEvents();
        
        if (events.Count == 0)
        {
            throw new Exception("No events found.");
        }
        
        return events.Select(e => new ResponseEventDto()
        {
            Id = e.Id,
            Title = e.Title,
            Description = e.Description,
            StartTime = e.StartTime,
            EndTime = e.EndTime,
            VenueId = e.VenueId,
            CreatedAt = e.CreatedAt,
            UpdatedAt = e.UpdatedAt
        }).ToList();
    }

    public async Task<ResponseEventDto> UpdateEvent(UpdateEventDto updateEventDto)
    {
        var eventToBeUpdated = new Event
        {
            Id = updateEventDto.Id,
            Title = updateEventDto.Title,
            Description = updateEventDto.Description,
            StartTime = updateEventDto.StartTime,
            EndTime = updateEventDto.EndTime,
            VenueId = updateEventDto.VenueId,
        };
        
        var updatedEvent = await eventRepository.UpdateEvent(eventToBeUpdated);
        
        if (updatedEvent == null)
        {
            throw new Exception($"Event with ID {updateEventDto.Id} not found.");
        }
        
        return new ResponseEventDto()
        {
            Id = updatedEvent.Id,
            Title = updatedEvent.Title,
            Description = updatedEvent.Description,
            StartTime = updatedEvent.StartTime,
            EndTime = updatedEvent.EndTime,
            VenueId = updatedEvent.VenueId,
            CreatedAt = updatedEvent.CreatedAt,
            UpdatedAt = updatedEvent.UpdatedAt
        };
    }

    public async Task DeleteEvent(string eventId)
    {
        await eventRepository.DeleteEvent(eventId);
    }
}