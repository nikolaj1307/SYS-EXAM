using SharedModels.Event;

namespace EventService.Service;

public interface IEventService
{
    Task<ResponseEventDto> CreateEvent(CreateEventDto createEventDto);
    Task<ResponseEventDto> GetEventById(string eventId);
    Task<List<ResponseEventDto>> GetAllEvents();
    Task<ResponseEventDto> UpdateEvent(UpdateEventDto updateEventDto);
    Task DeleteEvent(string eventId);
}