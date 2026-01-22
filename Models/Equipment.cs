using System;
using System.Collections.Generic;

namespace FitnessClubMembershipSystem.Models;

public partial class Equipment
{
    public int EquipmentId { get; set; }

    public int Amount { get; set; }

    public string Brand { get; set; } = null!;
}
