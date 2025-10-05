using System;
using System.Collections.Generic;

namespace OnlineShopUebung.Models;

public partial class Bestellung
{
    public int Bestellnummer { get; set; }

    public int Kundennummer { get; set; }

    public DateOnly Bestelldatum { get; set; }

    public virtual Kunde KundennummerNavigation { get; set; } = null!;

    public virtual ICollection<Position> Positions { get; set; } = new List<Position>();
}
