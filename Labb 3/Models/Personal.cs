using System;
using System.Collections.Generic;

namespace Labb_3.Models;

public partial class Personal
{
    public int PersonalId { get; set; }

    public string Fornamn { get; set; } = null!;

    public string Efternamn { get; set; } = null!;

    public string Personnummer { get; set; } = null!;

    public string? Adress { get; set; }

    public string? Telefonnummer { get; set; }

    public int YrkeId { get; set; }

    public virtual ICollection<Betyg> Betygs { get; set; } = new List<Betyg>();

    public virtual ICollection<Klass> Klasses { get; set; } = new List<Klass>();

    public virtual Yrke Yrke { get; set; } = null!;
}
