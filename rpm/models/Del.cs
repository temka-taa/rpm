using System;
using System.Collections.Generic;

namespace rpm.models;

public partial class Del
{
    public int Id { get; set; }

    public int? IdAd { get; set; }

    public int? IdUs { get; set; }

    public string? Adress { get; set; }

    public string? Status { get; set; }

    public DateOnly? CrAdd { get; set; }

    public virtual Ad? IdAdNavigation { get; set; }

    public virtual U? IdUsNavigation { get; set; }
}
