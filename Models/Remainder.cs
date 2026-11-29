using System;
using System.Collections.Generic;

namespace ToAndR;

public partial class Remainder
{
    public int IdRemainder { get; set; }

    public string? IdMaterial { get; set; }

    public int? Remainder1 { get; set; }

    public int? MinRemainder { get; set; }

    public int? IdPlace { get; set; }

    public virtual Material? IdMaterialNavigation { get; set; }

    public virtual Place? IdPlaceNavigation { get; set; }
}
