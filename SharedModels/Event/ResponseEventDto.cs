namespace SharedModels.Event;

public class ResponseEventDto
{
    public required string Id { get; set; } 
    public required string Title { get; set; }
    public required string Description { get; set; } 
    public required string VenueId { get; set; } 
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}