using System;
using System.Collections.Generic;

namespace Labb_3.Models;

public partial class Betyg
{
    public int BetygId { get; set; }

    public DateOnly Datum { get; set; }

    public int BetygsskalaId { get; set; }

    public int KursId { get; set; }

    public int StudentId { get; set; }

    public int PersonalId { get; set; }

    public virtual Betygsskala Betygsskala { get; set; } = null!;

    public virtual Kur Kurs { get; set; } = null!;

    public virtual Personal Personal { get; set; } = null!;

    public virtual Student Student { get; set; } = null!;
}
