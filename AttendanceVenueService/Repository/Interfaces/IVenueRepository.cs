using Models;

namespace AttendanceVenueService.Repository.Interfaces;

public interface IVenueRepository
{
    Task<Venue> CreateVenue(Venue venue);
    Task<Venue?> GetVenueById(string venueId);
    Task<List<Venue>> GetAllVenues();
    Task<Venue?> UpdateVenue(Venue venue);
    Task DeleteVenue(string venueId);
}