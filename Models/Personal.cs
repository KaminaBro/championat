using System;
using System.Collections.Generic;

namespace ToAndR;

public partial class Personal
{
    public string Fio { get; set; } = null!;

    public int IdPersonal { get; set; }

    public string? Gmail { get; set; }

    public string? Phone { get; set; }

    public int? IdRole { get; set; }

    public string? DateRegistr { get; set; }

    public bool? Status { get; set; }

    public string? Password { get; set; }

    public int? IdCeh { get; set; }

    public int? IdCrew { get; set; }

    public virtual Role? IdRoleNavigation { get; set; }

    public virtual ICollection<Shop> ShopNameHeaderNavigations { get; set; } = new List<Shop>();

    public virtual ICollection<Shop> ShopNameMasterNavigations { get; set; } = new List<Shop>();
}
