using System;
using System.Collections.Generic;

namespace ToAndR;

public partial class TechRem
{
    public string? Name { get; set; }

    public string? Periodicity { get; set; }

    public string? Discription { get; set; }

    public string Code { get; set; } = null!;

    public virtual ICollection<TimeStandart> TimeStandarts { get; set; } = new List<TimeStandart>();
}
