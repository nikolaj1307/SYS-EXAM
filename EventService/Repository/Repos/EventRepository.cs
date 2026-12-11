using EventService.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using Models;
using Repository;

namespace EventService.Repository.Repos;

public class EventRepository(EventContext context) : IEventRepository
{
    public async Task<Event> CreateEvent(Event newEvent)
    {
        context.Events.Add(newEvent);
        await context.SaveChangesAsync();
        return newEvent;
    }

    public async Task<Event?> GetEventById(string eventId)
    {
        var fetchedEvent = await context.Events.FindAsync(eventId);
        return fetchedEvent;
    }

    public async Task<List<Event>> GetAllEvents()
    {
        var events = await context.Events.ToListAsync();
        return events;
    }

    public async Task<Event?> UpdateEvent(Event updateEvent)
    {
        var existingEvent = await context.Events.FindAsync(updateEvent.Id);
        
        if (existingEvent == null)
        {
            return null;
        }
        
        existingEvent.Title = updateEvent.Title;
        existingEvent.Description = updateEvent.Description;
        existingEvent.VenueId = updateEvent.VenueId;
        existingEvent.StartTime = updateEvent.StartTime;
        existingEvent.EndTime = updateEvent.EndTime;
        existingEvent.UpdatedAt = DateTime.UtcNow;
        
        await context.SaveChangesAsync();
        
        return existingEvent;
    }

    public async Task DeleteEvent(string eventId)
    {
        var existingEvent = await context.Events.FindAsync(eventId);
        if (existingEvent != null)
        {
            context.Events.Remove(existingEvent);
            await context.SaveChangesAsync();
        }
    }
}