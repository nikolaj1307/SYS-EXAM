using SharedModels.Attendance;
using SharedModels.Event;
using SharedModels.Venue;

namespace SharedModels.BFF;

public class OrganiserDetailsDto
{
    public ResponseEventDto Event { get; set; }
    public int Attendances { get; set; }
    public ResponseVenueDto Venue { get; set; }
}