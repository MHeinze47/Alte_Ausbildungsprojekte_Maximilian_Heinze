using System;

namespace Zahlen
{
    class Program
    {
        static void Main(string[] args)
        {
            Zahl2 eineZahl = new Zahl2();
            eineZahl.Eingabe(1);
            eineZahl.Ausgabe();
            Console.ReadKey();

            DatumSpeichern datum = new DatumSpeichern();
            datum.Speichern();
            datum.DatumAusgabe();
            Console.ReadKey();
        }
    }
}
