using System;
using System.Collections.Generic;

namespace OnlineShopUebung.Models;

public partial class Kunde
{
    public int Kundennummer { get; set; }

    public string Nachname { get; set; } = null!;

    public string Vorname { get; set; } = null!;

    public string Straße { get; set; } = null!;

    public int PLZ { get; set; }

    public string Ort { get; set; } = null!;

    public virtual ICollection<Bestellung> Bestellungs { get; set; } = new List<Bestellung>();
}
