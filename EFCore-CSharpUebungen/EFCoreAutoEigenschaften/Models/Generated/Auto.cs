using System;
using System.Collections.Generic;

namespace EFCoreAutoEigenschaften.Models;

public partial class Auto
{
    public int AutoId { get; set; }

    public int Ps { get; set; }

    public int MarkeId { get; set; }

    public int FarbeId { get; set; }

    public virtual Farbe Farbe { get; set; } = null!;

    public virtual Marke Marke { get; set; } = null!;
}
