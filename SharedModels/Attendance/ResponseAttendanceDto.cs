namespace SharedModels.Attendance;

public class ResponseAttendanceDto
{
    public required string Id { get; set; }
    public required string EventId { get; set; }
    public required string AttendeeEmail { get; set; }
    public DateTime CreatedAt { get; set; }
}