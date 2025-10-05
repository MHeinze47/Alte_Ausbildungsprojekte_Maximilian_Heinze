using System;

namespace EvaPrinzip
{
    class EvaPrinzip
    {
        static void Main(string[] args)
        {
            int[] zahlen = Eingabe();
            if (zahlen == null)
            {
                Console.WriteLine("Es gab einen Fehler!");
                return;
            }
            int[] ergebnisse = Verarbeitung(zahlen);   
            Ausgabe(ergebnisse);
            Console.ReadKey();
        }

        private static int[] Eingabe()
        {
            Console.WriteLine("Bitte geben sie eine Zahl ein: ");
            string eingabe = Console.ReadLine();
            int zahl1;
            bool istZahl = int.TryParse(eingabe, out zahl1);
            if (!istZahl)
            {
                Console.WriteLine("Du DAU hast keine Zahl eingegeben!");
                return null;
            }
            Console.WriteLine("Bitte geben sie eine weitere Zahl ein: ");
            eingabe = Console.ReadLine();
            int zahl2;
            istZahl = int.TryParse(eingabe, out zahl2);
            if (!istZahl)
            {
                Console.WriteLine("Du DAU hast keine Zahl eingegeben!");
                return null;
            }
            int[] ziffern = { zahl1, zahl2 };
            return ziffern;
        }
        private static int[] Verarbeitung(int[] ziffern)
        {
            // Addieren
            int summe = ziffern[0] + ziffern[1];

            // Multiplizieren
            int produkt = ziffern[0] * ziffern[1];

            int[] ergebnisse = { summe, produkt };
            return ergebnisse;
        }
        private static void Ausgabe(int[] ergebnisse)
        {
            Console.WriteLine("Die Summe ist " + ergebnisse[0] + ", das Produkt ist " + ergebnisse[1]);
        }
    }
}
