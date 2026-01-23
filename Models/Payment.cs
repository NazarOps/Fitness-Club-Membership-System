using System;
using System.Collections.Generic;

namespace FitnessClubMembershipSystem.Models;

public partial class Payment
{
    public int TransactionId { get; set; }

    public int MembershipId { get; set; }

    public DateOnly TransactionDate { get; set; }

    public int Amount { get; set; }

    public virtual Membership Membership { get; set; } = null!;


    // to be continued
}
