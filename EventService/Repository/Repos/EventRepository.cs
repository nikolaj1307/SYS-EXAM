using EventService.Repository.Interfaces;
using Models;

namespace EventService.Repository.Repos;

public class EventRepository : IEventRepository
{
    public Task<Event> CreateEvent(Event newEvent)
    {
        throw new NotImplementedException();
    }

    public Task<Event> GetEventById(string eventId)
    {
        throw new NotImplementedException();
    }

    public Task<List<Event>> GetAllEvents()
    {
        throw new NotImplementedException();
    }

    public Task<Event> UpdateEvent(Event updateEvent)
    {
        throw new NotImplementedException();
    }

    public Task DeleteEvent(string eventId)
    {
        throw new NotImplementedException();
    }
}