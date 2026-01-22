using System;
using System.Collections.Generic;

namespace FitnessClubMembershipSystem.Models;

public partial class Customer
{
    public int UserId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;
}
