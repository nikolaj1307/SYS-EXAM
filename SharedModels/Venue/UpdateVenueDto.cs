namespace SharedModels.Venue;

public class UpdateVenueDto
{
    public required string Id { get; set; }
    public required string Name { get; set; }
    public required string Location { get; set; }
    public int Capacity { get; set; }
}