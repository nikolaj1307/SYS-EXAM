using SharedModels.Attendance;
using SharedModels.BFF;
using SharedModels.Event;
using SharedModels.Venue;

namespace BackendForFrontend.GraphQL;

public class Query(IHttpClientFactory httpClientFactory)
{
    private readonly HttpClient eventClient = httpClientFactory.CreateClient("EventService");
    private readonly HttpClient attendanceVenueClient = httpClientFactory.CreateClient("AttendanceVenueService");

    // Mobile app: compact programme
    public async Task<List<MobileDetailsDto>> GetMobileProgramme()
    {
        var events = await eventClient.GetFromJsonAsync<List<ResponseEventDto>>(
            "/EventService/getAllEvents");

        if (events == null)
            return [];
        
        var venueIds = events
            .Select(e => e.VenueId)
            .Distinct()
            .ToList();

        // Fetch each unique venue only once.
        var venueTasks = venueIds.Select(id =>
            attendanceVenueClient.GetFromJsonAsync<ResponseVenueDto>(
                $"/VenueService/getVenueById/{id}"));

        var venues = await Task.WhenAll(venueTasks);

        var venueLookup = venues
            .Where(v => v != null)
            .ToDictionary(v => v.Id, v => v.Name);

        return events.Select(e => new MobileDetailsDto()
        {
            EventId = e.Id,
            Title = e.Title,
            Description = e.Description,
            StartTime = e.StartTime,
            EndTime = e.EndTime,
            VenueName = venueLookup.GetValueOrDefault(e.VenueId)
        }).ToList();
    }
    
    // Organiser app: Detailed dashboard
    public async Task<OrganiserDetailsDto> GetOrganiserDetails(string eventId)
    {
        // Event details
        var eventTask =
            eventClient.GetFromJsonAsync<ResponseEventDto>(
            $"/EventService/getEventById/{eventId}");
        
        // Attendance details
        var attendanceTask =
            attendanceVenueClient.GetFromJsonAsync<List<ResponseAttendanceDto>>(
            $"/AttendanceService/getAllAttendancesByEventId/{eventId}");
       
        await Task.WhenAll(eventTask, attendanceTask);
        
        var fetchedEvent = await eventTask;
        
        if (fetchedEvent == null)
            return null;
        
        var fetchedAttendances = await attendanceTask;
        
        if (fetchedAttendances == null)
            return null;
        
        // Fetch venue
        var venue = await attendanceVenueClient.GetFromJsonAsync<ResponseVenueDto>(
            $"/VenueService/getVenueById/{fetchedEvent.VenueId}");
        
        var attendances = fetchedAttendances.Count;
        
        return new OrganiserDetailsDto
        {
            Event = fetchedEvent, Attendances = attendances, Venue = venue
        };
    }
}