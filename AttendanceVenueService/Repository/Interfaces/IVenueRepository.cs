using Models;

namespace AttendanceVenueService.Repository.Interfaces;

public interface IVenueRepository
{
    Task<Venue> CreateVenue(Venue venue);
    Task<Venue?> GetVenue(string id);
    Task<List<Venue>> GetVenues();
    Task<Venue?> UpdateVenue(Venue venue);
    Task DeleteVenue(string id);
}