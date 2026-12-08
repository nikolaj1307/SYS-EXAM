using Models;

namespace AttendanceVenueService.Repository.Interfaces;

public interface IAttendanceRepository
{
    Task<Attendance> CreateAttendance(Attendance attendance);
    Task<Attendance> GetAttendance(string id);
    Task<List<Attendance>> GetAttendances();
    Task<Attendance> UpdateAttendance(Attendance attendance);
    Task DeleteAttendance(string id);
    

}