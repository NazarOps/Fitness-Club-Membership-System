using System;
using System.Collections.Generic;

namespace FitnessClubMembershipSystem.Models;

public partial class ClassEnrollment
{
    public int ScheduleId { get; set; }

    public int UserId { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public virtual ClassSchedule Schedule { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
