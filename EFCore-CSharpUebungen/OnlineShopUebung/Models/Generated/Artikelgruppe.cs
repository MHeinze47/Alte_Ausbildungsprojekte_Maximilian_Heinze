using System;
using System.Collections.Generic;

namespace OnlineShopUebung.Models;

public partial class Artikelgruppe
{
    public int Artikelgruppennummer { get; set; }

    public string Bezeichnung { get; set; } = null!;

    public int? Rabatt { get; set; }

    public virtual ICollection<Artikel> Artikels { get; set; } = new List<Artikel>();
}
