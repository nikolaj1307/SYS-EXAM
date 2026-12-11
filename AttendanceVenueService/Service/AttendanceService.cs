using AttendanceVenueService.Repository.Interfaces;
using AttendanceVenueService.Service.Interfaces;
using Models;
using SharedModels.Attendance;

namespace AttendanceVenueService.Service;

public class AttendanceService(IAttendanceRepository attendanceRepository) : IAttendanceService
{
    public async Task<ResponseAttendanceDto> CreateAttendance(CreateAttendanceDto createAttendanceDto)
    {
        var attendance = new Attendance
        {
            Id = Guid.NewGuid().ToString(),
            EventId = createAttendanceDto.EventId,
            AttendeeEmail = createAttendanceDto.AttendeeEmail,
            CreatedAt = DateTime.UtcNow,
        };
        
        var createdAttendance = await attendanceRepository.CreateAttendance(attendance);
        
        return new ResponseAttendanceDto()
        {
            Id = createdAttendance.Id,
            EventId = createdAttendance.EventId,
            AttendeeEmail = createdAttendance.AttendeeEmail,
            CreatedAt = createdAttendance.CreatedAt
        };
    }

    public async Task<ResponseAttendanceDto> GetAttendanceById(string attendanceId)
    {
       var attendance = await attendanceRepository.GetAttendanceById(attendanceId);
       
        if (attendance == null)
        {
            throw new Exception($"Attendance with ID {attendanceId} not found.");
        }

        return new ResponseAttendanceDto()
        {
            Id = attendance.Id,
            EventId = attendance.EventId,
            AttendeeEmail = attendance.AttendeeEmail,
            CreatedAt = attendance.CreatedAt
        };
    }

    public async Task<List<ResponseAttendanceDto>> GetAllAttendancesByEventId(string eventId)
    {
        var attendances = await attendanceRepository.GetAllAttendancesByEventId(eventId);
        
        if (attendances.Count == 0)
        {
            throw new Exception($"No attendances found for Event ID {eventId}.");
        }
        
        return attendances.Select(a => new ResponseAttendanceDto()
        {
            Id = a.Id,
            EventId = a.EventId,
            AttendeeEmail = a.AttendeeEmail,
            CreatedAt = a.CreatedAt
        }).ToList();
    }

    public async Task DeleteAttendance(string attendanceId)
    {
        await attendanceRepository.DeleteAttendance(attendanceId);
    }
}