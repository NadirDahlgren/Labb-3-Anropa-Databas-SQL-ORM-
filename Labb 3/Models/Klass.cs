using System;
using System.Collections.Generic;

namespace Labb_3.Models;

public partial class Klass
{
    public int KlassId { get; set; }

    public string Namn { get; set; } = null!;

    public int PersonalId { get; set; }

    public virtual Personal Personal { get; set; } = null!;

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
