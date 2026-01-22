using System;
using System.Collections.Generic;

namespace FitnessClubMembershipSystem.Models;

public partial class ClassSchedule
{
    public int ScheduleId { get; set; }

    public int ClassId { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public virtual Class Class { get; set; } = null!;

    public virtual ICollection<ClassEnrollment> ClassEnrollments { get; set; } = new List<ClassEnrollment>();
}
