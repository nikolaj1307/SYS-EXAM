using SharedModels.Attendance;

namespace AttendanceVenueService.Service.Interfaces;

public interface IAttendanceService
{
    Task<ResponseAttendanceDto> CreateAttendance(CreateAttendanceDto createAttendanceDto);
    Task<ResponseAttendanceDto> GetAttendanceById(string attendanceId);
    Task<List<ResponseAttendanceDto>> GetAllAttendancesByEventId(string eventId);
    Task DeleteAttendance(string attendanceId);
}