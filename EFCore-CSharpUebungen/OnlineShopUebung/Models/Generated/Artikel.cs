using System;
using System.Collections.Generic;

namespace OnlineShopUebung.Models;

public partial class Artikel
{
    public int Artikelnummer { get; set; }

    public string Bezeichnung { get; set; } = null!;

    public int? Preis { get; set; }

    public int? Artikelgruppennummer { get; set; }

    public virtual Artikelgruppe? ArtikelgruppennummerNavigation { get; set; }

    public virtual ICollection<Position> Positions { get; set; } = new List<Position>();
}
