using HotChocolate.Authorization;
using SharedModels.Attendance;
using SharedModels.BFF;
using SharedModels.Event;
using SharedModels.Venue;
using Polly.CircuitBreaker;

namespace BackendForFrontend.GraphQL;

public class Query(
    IHttpClientFactory httpClientFactory,
    ILogger<Query> logger)
{
    private readonly HttpClient eventClient =
        httpClientFactory.CreateClient("EventService");

    private readonly HttpClient attendanceVenueClient =
        httpClientFactory.CreateClient("AttendanceVenueService");

    // Mobile app: compact programme
    public async Task<List<MobileDetailsDto>> GetMobileProgramme()
    {
        List<ResponseEventDto>? events;
        
        try
        {
            events = await eventClient.GetFromJsonAsync<List<ResponseEventDto>>(
                "/EventService/getAllEvents");
        }
        catch (BrokenCircuitException ex)
        {
            logger.LogWarning(ex, "EventService circuit breaker is open.");
            throw new GraphQLException("EventService is temporarily unavailable.");
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "EventService request failed.");
            throw new GraphQLException("EventService is unavailable.");
        }
        
        if (events == null)
            return [];

        var venueIds = events
            .Select(e => e.VenueId)
            .Distinct()
            .ToList();
        
        var venueTasks = venueIds.Select(async id =>
        {
            try
            {
                return await attendanceVenueClient.GetFromJsonAsync<ResponseVenueDto>(
                    $"/VenueService/getVenueById/{id}");
            }
            catch (BrokenCircuitException ex)
            {
                logger.LogWarning(ex, "VenueService circuit breaker is open for venue {VenueId}.", id);
                throw new GraphQLException("VenueService is temporarily unavailable.");
            }
            catch (HttpRequestException ex)
            {
                logger.LogWarning(ex, "VenueService request failed for venue {VenueId}.", id);
                throw new GraphQLException("VenueService is unavailable.");
            }
        });

        var venues = await Task.WhenAll(venueTasks);

        var venueLookup = venues
            .Where(v => v != null)
            .ToDictionary(v => v!.Id, v => v!.Name);

        return events.Select(e => new MobileDetailsDto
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
    [Authorize(Policy = "OrganiserOnly")]
    public async Task<OrganiserDetailsDto> GetOrganiserDetails(string eventId)
    {
        // Fetch event and attendance information concurrently.
        var eventTask = eventClient.GetFromJsonAsync<ResponseEventDto>(
            $"/EventService/getEventById/{eventId}");

        var attendanceTask = attendanceVenueClient
            .GetFromJsonAsync<List<ResponseAttendanceDto>>(
                $"/AttendanceService/getAllAttendancesByEventId/{eventId}");

        ResponseEventDto? fetchedEvent;

        try
        {
            fetchedEvent = await eventTask;
        }
        catch (BrokenCircuitException ex)
        {
            logger.LogWarning(ex, "EventService circuit breaker is open.");
            throw new GraphQLException("EventService is temporarily unavailable.");
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "EventService request failed.");
            throw new GraphQLException("EventService is unavailable.");
        }

        if (fetchedEvent == null)
            throw new GraphQLException("Event information is unavailable.");
        
        List<ResponseAttendanceDto>? fetchedAttendances = null;

        try
        {
            fetchedAttendances = await attendanceTask;
        }
        catch (BrokenCircuitException ex)
        {
            logger.LogWarning(ex, "AttendanceService circuit breaker is open.");
            throw new GraphQLException("AttendanceService is temporarily unavailable.");
        }
        catch (HttpRequestException ex)
        {
            logger.LogWarning(ex, "AttendanceService request failed.");
            throw new GraphQLException("AttendanceService is unavailable.");
        }

        ResponseVenueDto? venue = null;

        try
        {
            venue = await attendanceVenueClient.GetFromJsonAsync<ResponseVenueDto>(
                $"/VenueService/getVenueById/{fetchedEvent.VenueId}");
        }
        catch (BrokenCircuitException ex)
        {
            logger.LogWarning(ex, "VenueService circuit breaker is open.");
            throw new GraphQLException("VenueService is temporarily unavailable.");
        }
        catch (HttpRequestException ex)
        {
            logger.LogWarning(ex, "VenueService request failed.");
            throw new GraphQLException("VenueService is unavailable.");
        }

        return new OrganiserDetailsDto
        {
            Event = fetchedEvent,
            Attendances = fetchedAttendances.Count,
            Venue = venue
        };
    }
}
