using System;
using System.Collections.Generic;

namespace FitnessClubMembershipSystem.Models;

public partial class Role
{
    public int RoleId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Account> Accounts { get; set; } = new List<Account>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
