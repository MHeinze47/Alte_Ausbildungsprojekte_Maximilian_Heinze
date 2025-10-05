using System;

namespace Eva2
{
    class Eva2
    {
        static void Main(string[] args)
        {
            int[] zahlen = Eingabe();
            if (zahlen == null)
            {
                Console.WriteLine("Es gab einen Fehler!");
                return;
            }
            Verarbeitungsergebnis ergebnisse = Verarbeitung(zahlen);   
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
        private static Verarbeitungsergebnis Verarbeitung(int[] ziffern)
        {
            // Addieren
            int summe = ziffern[0] + ziffern[1];

            // Multiplizieren
            int produkt = ziffern[0] * ziffern[1];

            // Division
            double quotioent = ziffern[0] / ziffern[1];


            Verarbeitungsergebnis ergebnisse = new Verarbeitungsergebnis();  //Links Reserviert das Wort; Rechts erstellt es erst
            ergebnisse.Summe = summe;
            ergebnisse.Produkt = produkt;
            ergebnisse.Quotient = quotioent;

            return ergebnisse;
        }
        private static void Ausgabe(Verarbeitungsergebnis ergebnisse)
        {
            Console.WriteLine("Die Summe ist " + ergebnisse.Summe + ", das Produkt ist " + ergebnisse.Produkt);
        }
    }

    /*
    class Verarbeitungsergebnis  // Damit man verschiedene Daten in einer Variablen zurückgeben kann
    {
        public int Summe;
        public int Produkt;
        public double Quotient;
    }
    */

}
