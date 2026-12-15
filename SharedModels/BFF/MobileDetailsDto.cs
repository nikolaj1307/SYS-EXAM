namespace SharedModels.BFF;

public class MobileDetailsDto
{
    public string EventId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string VenueName { get; set; }
}