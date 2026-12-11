namespace SharedModels.Event;

public class UpdateEventDto
{
    public required string Id { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required string VenueId { get; set; } 
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
}