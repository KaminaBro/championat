using System;
using System.Collections.Generic;

namespace ToAndR;

public partial class TimeStandart
{
    public int IdTime { get; set; }

    public int? IdEquipment { get; set; }

    public string? IdTypeToir { get; set; }

    public string? Time { get; set; }

    public virtual Equipment? IdEquipmentNavigation { get; set; }

    public virtual TechRem? IdTypeToirNavigation { get; set; }
}
