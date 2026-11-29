using System;
using System.Collections.Generic;

namespace ToAndR;

public partial class Role
{
    public int IdRole { get; set; }

    public string? NameRole { get; set; }

    public virtual ICollection<Personal> Personals { get; set; } = new List<Personal>();
}
