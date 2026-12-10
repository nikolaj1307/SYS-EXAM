using Models;

namespace EventService.Repository.Interfaces;

public interface IEventRepository
{
    Task<Event> CreateEvent(Event newEvent);
    Task<Event?> GetEventById(string eventId);
    Task<List<Event>> GetAllEvents();
    Task<Event?> UpdateEvent(Event updateEvent);
    Task DeleteEvent(string eventId);
}