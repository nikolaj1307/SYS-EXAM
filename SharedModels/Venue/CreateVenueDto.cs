namespace SharedModels.Venue;

public class CreateVenueDto
{
    public required string Name { get; set; }
    public required string Location { get; set; }
    public int Capacity { get; set; }
    
}