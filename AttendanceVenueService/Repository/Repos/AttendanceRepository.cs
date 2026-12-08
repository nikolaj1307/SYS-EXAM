using AttendanceVenueService.Repository.Interfaces;
using Models;

namespace AttendanceVenueService.Repository.Repos;

public class AttendanceRepository : IAttendanceRepository
{
    public Task<Attendance> CreateAttendance(Attendance attendance)
    {
        throw new NotImplementedException();
    }

    public Task<Attendance> GetAttendance(string id)
    {
        throw new NotImplementedException();
    }

    public Task<List<Attendance>> GetAttendances()
    {
        throw new NotImplementedException();
    }

    public Task<Attendance> UpdateAttendance(Attendance attendance)
    {
        throw new NotImplementedException();
    }

    public Task DeleteAttendance(string id)
    {
        throw new NotImplementedException();
    }
}