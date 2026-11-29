using System;
using System.Collections.Generic;

namespace ToAndR;

public partial class Equipment
{
    public int IdEquipment { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<TimeStandart> TimeStandarts { get; set; } = new List<TimeStandart>();
}
