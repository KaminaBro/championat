using System;
using System.Collections.Generic;

namespace ToAndR;

public partial class Crew
{
    public string? NameCrew { get; set; }

    public int? Quantity { get; set; }

    public int IdCrew { get; set; }

    public virtual ICollection<Shop> Shops { get; set; } = new List<Shop>();
}
