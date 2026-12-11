using System;
using System.Collections.Generic;

namespace Models;

public partial class Attendance
{
    public string Id { get; set; } = null!;

    public string EventId { get; set; } = null!;

    public string AttendeeEmail { get; set; } = null!;

    public DateTime CreatedAt { get; set; }
}
