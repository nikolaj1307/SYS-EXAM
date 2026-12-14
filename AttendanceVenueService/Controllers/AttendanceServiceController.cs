using AttendanceVenueService.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using SharedModels.Attendance;

namespace AttendanceVenueService.Controllers;

[ApiController]
[Route("[controller]")]
public class AttendanceServiceController(IAttendanceService attendanceService) : ControllerBase
{
    [HttpPost("createAttendance", Name = "CreateAttendance")]
    public async Task<ActionResult<ResponseAttendanceDto>> CreateAttendance([FromBody] CreateAttendanceDto createAttendanceDto)
    {
        var attendance = await attendanceService.CreateAttendance(createAttendanceDto);
        
        return Ok(attendance);
    }
    
    [HttpGet("getAttendanceById/{attendanceId}", Name = "GetAttendanceById")]
    public async Task<ActionResult<ResponseAttendanceDto>> GetAttendanceById(string attendanceId)
    {
        var attendance = await attendanceService.GetAttendanceById(attendanceId);
        
        return Ok(attendance);
    }

    [HttpGet("getAllAttendancesByEventId/{eventId}", Name = "GetAllAttendancesByEventId")]
    public async Task<ActionResult<List<ResponseAttendanceDto>>> GetAllAttendancesByEventId(string eventId)
    {
        var attendances = await attendanceService.GetAllAttendancesByEventId(eventId);
        
        return Ok(attendances);
    }

    [HttpDelete("deleteAttendance/{attendanceId}", Name = "DeleteAttendance")]
    public async Task<IActionResult> DeleteAttendance(string attendanceId)
    {
        await attendanceService.DeleteAttendance(attendanceId);
        
        return Ok("Attendance deleted successfully");
    }
}