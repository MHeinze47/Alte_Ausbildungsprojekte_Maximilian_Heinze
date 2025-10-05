using System;
using System.Collections.Generic;

namespace EFCoreAutoEigenschaften.Models;

public partial class Farbe
{
    public int FarbeId { get; set; }

    public string Bezeichnung { get; set; } = null!;

    public string HexCode { get; set; } = null!;

    public virtual ICollection<Auto> Autos { get; set; } = new List<Auto>();
}
