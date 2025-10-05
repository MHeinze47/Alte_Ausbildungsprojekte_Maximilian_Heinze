using System;
using System.Collections.Generic;

namespace OnlineShopUebung.Models;

public partial class Position
{
    public int Bestellnummer { get; set; }

    public int Artikelnummer { get; set; }

    public int? Menge { get; set; }

    public virtual Artikel ArtikelnummerNavigation { get; set; } = null!;

    public virtual Bestellung BestellnummerNavigation { get; set; } = null!;
}
