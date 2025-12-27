using System;
using System.Collections.Generic;

namespace rpm.models;

public partial class U
{
    public int Id { get; set; }

    public int? Priority { get; set; }

    public string Name { get; set; } = null!;

    public string? Surname { get; set; }

    public string? Email { get; set; }

    public string PNumb { get; set; } = null!;

    public DateOnly? DateRegist { get; set; }

    public string? Passw { get; set; }

    public virtual ICollection<Ad> Ads { get; set; } = new List<Ad>();

    public virtual ICollection<Del> Dels { get; set; } = new List<Del>();

    public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();

    public virtual ICollection<Jalob> Jalobs { get; set; } = new List<Jalob>();
}
