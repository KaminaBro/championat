using System;
using System.Collections.Generic;

namespace ToAndR;

public partial class Unit
{
    public int IdUnit { get; set; }

    public string? UnitName { get; set; }

    public virtual ICollection<Material> Materials { get; set; } = new List<Material>();
}
