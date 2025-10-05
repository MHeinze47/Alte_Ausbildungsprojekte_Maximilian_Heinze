using System;

namespace TastaturUndBildschirm
{
    class TastaturUndBildschirm
    {
        static void Main(string[] args)
        {
            Bildschirm.ZeileAusgeben("Bitte gib deinen Namen ein: ");
            string meinName = Tastatur.Eingeben();

            Bildschirm.Ausgeben("Hallo " + meinName);
            Tastatur.TasteEingeben();
        }
    }

    public class Bildschirm
    {
        public static void Ausgeben(string ausgabe)
        {
            Console.Write(ausgabe);
        }

        public static void ZeileAusgeben(string zeile)
        {
            Console.WriteLine(zeile);
        }
    }

    public class Tastatur
    {
        public static string Eingeben()
        {
            string eingabe = Console.ReadLine();
            return eingabe;
        }

        public static ConsoleKeyInfo TasteEingeben()
        {
            ConsoleKeyInfo tasteEingabe = Console.ReadKey();
            return tasteEingabe;
        }
    }
}
