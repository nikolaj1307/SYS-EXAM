using AttendanceVenueService.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using Models;
using Repository;

namespace AttendanceVenueService.Repository.Repos;

public class AttendanceRepository(AttendanceVenueContext context) : IAttendanceRepository
{
    public async Task<Attendance> CreateAttendance(Attendance attendance)
    {
        context.Attendances.Add(attendance);
        await context.SaveChangesAsync();
        return attendance;
    }

    public async Task<Attendance?> GetAttendanceById(string id)
    {
        var fetchedAttendance = await context.Attendances.FindAsync(id);
        return fetchedAttendance;
    }

    public async Task<List<Attendance>> GetAllAttendancesByEventId(string eventId)
    {
        var attendances = await context.Attendances.Where(a => a.EventId == eventId).ToListAsync();
        return attendances;
    }

    public async Task DeleteAttendance(string id)
    {
        var existingAttendance = await context.Attendances.FindAsync(id);
        if (existingAttendance != null)
        {
            context.Attendances.Remove(existingAttendance);
            await context.SaveChangesAsync();
        }
    }
}