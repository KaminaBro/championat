using System;
using System.Collections.Generic;

namespace ToAndR;

public partial class Place
{
    public int IdPlace { get; set; }

    public string? Place1 { get; set; }

    public virtual ICollection<Remainder> Remainders { get; set; } = new List<Remainder>();
}
