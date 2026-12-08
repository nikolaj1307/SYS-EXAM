using AttendanceVenueService.Repository.Interfaces;
using Models;

namespace AttendanceVenueService.Repository.Repos;

public class VenueRepository : IVenueRepository
{
    public Task<Venue> CreateVenue(Venue venue)
    {
        throw new NotImplementedException();
    }

    public Task<Venue> GetVenue(string id)
    {
        throw new NotImplementedException();
    }

    public Task<List<Venue>> GetVenues()
    {
        throw new NotImplementedException();
    }

    public Task<Venue> UpdateVenue(Venue venue)
    {
        throw new NotImplementedException();
    }

    public Task DeleteVenue(string id)
    {
        throw new NotImplementedException();
    }
}