using System;
using System.Collections.Generic;

namespace ToAndR;

public partial class Shop
{
    public int IdCeh { get; set; }

    public string? NameCeh { get; set; }

    public string? Purpose { get; set; }

    public int? IdCrew { get; set; }

    public string? IdEnterprise { get; set; }

    public int? NameHeader { get; set; }

    public int? NameMaster { get; set; }

    public virtual Crew? IdCrewNavigation { get; set; }

    public virtual ICollection<Mecha> Mechas { get; set; } = new List<Mecha>();

    public virtual Personal? NameHeaderNavigation { get; set; }

    public virtual Personal? NameMasterNavigation { get; set; }
}
