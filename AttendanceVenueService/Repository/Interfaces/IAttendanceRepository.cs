using Models;

namespace AttendanceVenueService.Repository.Interfaces;

public interface IAttendanceRepository
{
    Task<Attendance> CreateAttendance(Attendance attendance);
    Task<Attendance?> GetAttendance(string id);
    Task<List<Attendance>> GetAttendances();
    Task DeleteAttendance(string id);
    

}