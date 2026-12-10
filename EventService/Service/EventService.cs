using EventService.Repository.Interfaces;

namespace EventService.Service;


public class EventService(IEventRepository eventRepository) : IEventService
{
    
}