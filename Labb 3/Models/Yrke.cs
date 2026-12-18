using System;
using System.Collections.Generic;

namespace Labb_3.Models;

public partial class Yrke
{
    public int YrkeId { get; set; }

    public string Namn { get; set; } = null!;

    public virtual ICollection<Personal> Personals { get; set; } = new List<Personal>();
}
