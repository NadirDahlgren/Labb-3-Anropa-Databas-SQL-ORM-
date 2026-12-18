using System;
using System.Collections.Generic;

namespace Labb_3.Models;

public partial class Kur
{
    public int KursId { get; set; }

    public string Namn { get; set; } = null!;

    public virtual ICollection<Betyg> Betygs { get; set; } = new List<Betyg>();
}
