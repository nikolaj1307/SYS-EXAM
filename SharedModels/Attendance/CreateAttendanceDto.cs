namespace SharedModels.Attendance;

public class CreateAttendanceDto
{
    public required string EventId { get; set; }
    public required string AttendeeEmail { get; set; } 
}