using System;
using System.Collections.Generic;

namespace rpm.models;

public partial class Jalob
{
    public int Id { get; set; }

    public int? IdUs { get; set; }

    public int? IdAd { get; set; }

    public string? Reason { get; set; }

    public string? Status { get; set; }

    public DateOnly? CrDate { get; set; }

    public virtual Ad? IdAdNavigation { get; set; }

    public virtual U? IdUsNavigation { get; set; }
}
