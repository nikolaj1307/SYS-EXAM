using Models;

namespace AttendanceVenueService.Repository.Interfaces;

public interface IAttendanceRepository
{
    Task<Attendance> CreateAttendance(Attendance attendance);
    Task<Attendance?> GetAttendanceById(string attendanceId);
    Task<List<Attendance>> GetAllAttendancesByEventId(string eventId);
    Task DeleteAttendance(string attendanceId);
}