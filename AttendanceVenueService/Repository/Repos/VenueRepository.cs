using AttendanceVenueService.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using Models;
using Repository;

namespace AttendanceVenueService.Repository.Repos;

public class VenueRepository(AttendanceVenueContext context) : IVenueRepository
{
    public async Task<Venue> CreateVenue(Venue venue)
    {
        context.Venues.Add(venue);
        await context.SaveChangesAsync();
        return venue;
    }

    public async Task<Venue?> GetVenueById(string id)
    {
        var fetchedVenue = await context.Venues.FindAsync(id);
        return fetchedVenue;
    }

    public async Task<List<Venue>> GetAllVenues()
    {
        var venues = await context.Venues.ToListAsync();
        return venues;
    }

    public async Task<Venue?> UpdateVenue(Venue venue)
    {
        var existingVenue = await context.Venues.FindAsync(venue.Id);

        if (existingVenue == null)
        {
            return null;
        }
        
        existingVenue.Name = venue.Name;
        existingVenue.Capacity = venue.Capacity;
        existingVenue.Location = venue.Location;
        existingVenue.UpdatedAt = DateTime.UtcNow;
        
        await context.SaveChangesAsync();
        
        return existingVenue;
    }

    public async Task DeleteVenue(string id)
    {
        var existingVenue = await context.Venues.FindAsync(id);
        if (existingVenue != null)
        {
            context.Venues.Remove(existingVenue);
            await context.SaveChangesAsync();
        }
    }
}