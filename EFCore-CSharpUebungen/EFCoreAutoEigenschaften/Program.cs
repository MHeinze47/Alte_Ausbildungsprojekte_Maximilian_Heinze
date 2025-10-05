using EFCoreAutoEigenschaften.Data;
using EFCoreAutoEigenschaften.Models;
using Microsoft.EntityFrameworkCore;

internal class Program
{
    private static void Main(string[] args)
    {
        EfcoreAutoEigenschaftenContext context = new EfcoreAutoEigenschaftenContext();

        var query = context.Autos
                    .Where(i => i.Marke.Bezeichnung != "Audi");

        var ergebnis = query
                       .Include(i => i.Marke)
                       .Include(i => i.Farbe)
                       .OrderBy(i => i.Farbe.Bezeichnung)
                       .ToList();

        foreach (var e in ergebnis)
        {
            Console.WriteLine($"Marke:      {e.Marke.Bezeichnung}");
            Console.WriteLine($"PS:         {e.Ps}");
            Console.WriteLine($"Farbe:      {e.Farbe.Bezeichnung}");
            Console.WriteLine($"FarbCode:   {e.Farbe.HexCode}");
            Console.WriteLine();
        }
    }
}

/*
// Erste Abfrage:
    var query = context.Autos
            .Where(i => i.Ps > 150)
            .Where(i => i.Farbe.Bezeichnung == "Rot");
    var ergebnis = query
                   .Include(i => i.Marke)
                   .Include(i => i.Farbe)
                   .ToList();

// Zweite Abfrage:
        var query = context.Autos
                    .Where(i => i.Marke.Bezeichnung != "Audi");

        var ergebnis = query
                       .Include(i => i.Marke)
                       .Include(i => i.Farbe)
                       .OrderBy(i => i.Farbe.Bezeichnung)
                       .ToList();
*/