using System;
using System.Collections.Generic;

namespace FitnessClubMembershipSystem.Models;

public partial class MembershipType
{
    public int MembershipTypeId { get; set; }

    public string Name { get; set; } = null!;

    public string AccessLevel { get; set; } = null!;

    public virtual ICollection<Membership> Memberships { get; set; } = new List<Membership>();
}
