using System;
using System.Collections.Generic;

namespace ToAndR;

public partial class Material
{
    public string CodeMaterial { get; set; } = null!;

    public string? Name { get; set; }

    public int? IdUnit { get; set; }

    public virtual Unit? IdUnitNavigation { get; set; }

    public virtual ICollection<Remainder> Remainders { get; set; } = new List<Remainder>();
}
