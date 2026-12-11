using SharedModels.Venue;

namespace AttendanceVenueService.Service.Interfaces;

public interface IVenueService
{
    Task<ResponseVenueDto> CreateVenue(CreateVenueDto createVenueDto);
    Task<ResponseVenueDto> GetVenueById(string venueId);
    Task<List<ResponseVenueDto>> GetAllVenues();
    Task<ResponseVenueDto> UpdateVenue(UpdateVenueDto updateVenueDto);
    Task DeleteVenue(string venueId);
}