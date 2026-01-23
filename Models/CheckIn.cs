using System;
using System.Collections.Generic;

namespace FitnessClubMembershipSystem.Models;

public partial class CheckIn
{
    public int CheckInId { get; set; }

    public int UserId { get; set; }

    public DateTime CheckInTime { get; set; }

    public virtual User User { get; set; } = null!;

    // to be continued
}
