using System;
using System.Collections.Generic;

namespace rpm.models;

public partial class Bronir
{
    public int Id { get; set; }

    public int? IdAd { get; set; }

    public int? IdUs { get; set; }

    public int? IdZakazch { get; set; }

    public DateOnly? DateBron { get; set; }

    public string? Status { get; set; }

    public bool? Ispaid { get; set; }
}
