using System;
using System.Collections.Generic;

namespace ToAndR;

public partial class Grafik
{
    public string? Equipment { get; set; }

    public int? IdMounth { get; set; }

    public string? ToId { get; set; }

    public string? PlaneDate { get; set; }

    public int? IdCrew { get; set; }

    public virtual Mounth? IdMounthNavigation { get; set; }

    public virtual TechRem? To { get; set; }
}
