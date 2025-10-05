using System;

namespace SomeCars
{
    class Program
    {
        static void Main(string[] args)
        {
            PKW pkw = new PKW(2);
            pkw.Geschwindigkeit = 54;
            Console.WriteLine($"Geschwindigkeit: {pkw.Geschwindigkeit} km/h");
            Console.WriteLine("Zwei Methoden aus der Fahrzeugklasse:");
            pkw.FarbeAnzeigen();
            pkw.BaujahrAnzeigen();
            Console.WriteLine("Drei CWs aus der PKW-Klasse:");
            Console.WriteLine(pkw.Farbe);
            Console.WriteLine(pkw.Baujahr);
            Console.WriteLine(pkw.AnzahlSitzplaetze);
            Console.ReadKey();
        }
    }
}
