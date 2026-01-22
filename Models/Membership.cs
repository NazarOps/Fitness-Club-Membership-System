using System;
using System.Collections.Generic;

namespace FitnessClubMembershipSystem.Models;

public partial class Membership
{
    public int MembershipId { get; set; }

    public int UserId { get; set; }

    public int MembershipTypeId { get; set; }

    public bool? IsActive { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public virtual MembershipType MembershipType { get; set; } = null!;

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual User User { get; set; } = null!;
}
