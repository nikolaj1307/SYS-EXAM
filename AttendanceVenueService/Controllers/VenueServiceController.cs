using AttendanceVenueService.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using SharedModels.Venue;

namespace AttendanceVenueService.Controllers;

[ApiController]
[Route("[controller]")]
public class VenueServiceController(IVenueService venueService) : ControllerBase
{
    [HttpPost("createVenue", Name = "CreateVenue")]
    public async Task<ActionResult<ResponseVenueDto>> CreateVenue([FromBody] CreateVenueDto createVenueDto)
    {
        var venue = await venueService.CreateVenue(createVenueDto);

        return Ok(venue);
    }
    
    [HttpGet("getVenueById/{venueId}", Name = "GetVenueById")]
    public async Task<ActionResult<ResponseVenueDto>> GetVenueById(string venueId)
    {
        var venue = await venueService.GetVenueById(venueId);
        
        return Ok(venue);
    }

    [HttpGet("getAllVenues", Name = "GetAllVenues")]
    public async Task<ActionResult<List<ResponseVenueDto>>> GetAllVenues()
    {
        var venues = await venueService.GetAllVenues();
        
        return Ok(venues);
    }

    [HttpPut("updateVenue", Name = "UpdateVenue")]
    public async Task<ActionResult<ResponseVenueDto>> UpdateVenue([FromBody] UpdateVenueDto updateVenueDto)
    {
        var updateVenue = await venueService.UpdateVenue(updateVenueDto);
        
        return Ok(updateVenue);
    }

    [HttpDelete("deleteVenue/{venueId}", Name = "DeleteVenue")]
    public async Task<IActionResult> DeleteVenue(string venueId)
    {
        await venueService.DeleteVenue(venueId);
        
        return Ok("Venue deleted successfully");
    }
}