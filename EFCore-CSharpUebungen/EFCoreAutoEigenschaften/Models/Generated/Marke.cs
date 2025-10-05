using System;
using System.Collections.Generic;

namespace EFCoreAutoEigenschaften.Models;

public partial class Marke
{
    public int MarkeId { get; set; }

    public string Bezeichnung { get; set; } = null!;

    public virtual ICollection<Auto> Autos { get; set; } = new List<Auto>();
}
