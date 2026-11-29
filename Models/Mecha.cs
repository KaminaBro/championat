using System;
using System.Collections.Generic;

namespace ToAndR;

public partial class Mecha
{
    public string IdMecha { get; set; } = null!;

    public int? IdCeh { get; set; }

    public string? NameEquipment { get; set; }

    public string? Model { get; set; }

    public string? Status { get; set; }

    public DateOnly? DateIn { get; set; }

    public DateOnly? EndGuarantee { get; set; }

    public string? ElectroPassport { get; set; }

    public DateOnly? DateUpdate { get; set; }

    public DateOnly? DateAdd { get; set; }

    public virtual Shop? IdCehNavigation { get; set; }
}
