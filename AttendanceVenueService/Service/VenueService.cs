using AttendanceVenueService.Repository.Interfaces;
using AttendanceVenueService.Service.Interfaces;
using Models;
using SharedModels.Venue;

namespace AttendanceVenueService.Service;

public class VenueService(IVenueRepository venueRepository) : IVenueService
{
    public async Task<ResponseVenueDto> CreateVenue(CreateVenueDto createVenueDto)
    {
        var venue = new Venue
        {
            Id = Guid.NewGuid().ToString(),
            Name = createVenueDto.Name,
            Location = createVenueDto.Location,
            Capacity = createVenueDto.Capacity,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var createdVenue = await venueRepository.CreateVenue(venue);

        return new ResponseVenueDto()
        {
            Id = createdVenue.Id,
            Name = createdVenue.Name,
            Location = createdVenue.Location,
            Capacity = createdVenue.Capacity,
            CreatedAt = createdVenue.CreatedAt,
            UpdatedAt = createdVenue.UpdatedAt
        };
    }

    public async Task<ResponseVenueDto> GetVenueById(string venueId)
    {
        var venue = await venueRepository.GetVenueById(venueId);
        
        if (venue == null)
        {
            throw new Exception($"Venue with ID {venueId} not found.");
        }

        return new ResponseVenueDto()
        {
            Id = venue.Id,
            Name = venue.Name,
            Location = venue.Location,
            Capacity = venue.Capacity,
            CreatedAt = venue.CreatedAt,
            UpdatedAt = venue.UpdatedAt
        };
    }

    public async Task<List<ResponseVenueDto>> GetAllVenues()
    {
        var venues = await venueRepository.GetAllVenues();
        
        if (venues.Count == 0)
        {
            throw new Exception("No venues found.");
        }
        
        return venues.Select(v => new ResponseVenueDto()
        {
            Id = v.Id,
            Name = v.Name,
            Location = v.Location,
            Capacity = v.Capacity,
            CreatedAt = v.CreatedAt,
            UpdatedAt = v.UpdatedAt
        }).ToList();
    }

    public async Task<ResponseVenueDto> UpdateVenue(UpdateVenueDto updateVenueDto)
    {
        var venueToBeUpdated = new Venue
        {
            Id = updateVenueDto.Id,
            Name = updateVenueDto.Name,
            Location = updateVenueDto.Location,
            Capacity = updateVenueDto.Capacity,
        };
        
        var updatedVenue = await venueRepository.UpdateVenue(venueToBeUpdated);

        if (updatedVenue == null)
        {
            throw new Exception($"Venue with ID {updateVenueDto.Id} not found.");
        }
        
        return new ResponseVenueDto()
        {
            Id = updatedVenue.Id,
            Name = updatedVenue.Name,
            Location = updatedVenue.Location,
            Capacity = updatedVenue.Capacity,
            CreatedAt = updatedVenue.CreatedAt,
            UpdatedAt = updatedVenue.UpdatedAt
        };
    }

    public async Task DeleteVenue(string venueId)
    {
        await venueRepository.DeleteVenue(venueId);
    }
}