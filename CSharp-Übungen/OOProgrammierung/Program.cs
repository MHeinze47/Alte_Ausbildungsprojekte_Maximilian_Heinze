using System;


namespace OOProgrammierung
{
    public class Program
    {
        static void Main(string[] args)
        {
            string wiederholung;
            do
            {
                Console.WriteLine("Welches Objekt möchten Sie berechnen? Quadrad / Rechteck?");
                string eingabe = Console.ReadLine().ToLower();
                string objekt = Eingabe(eingabe);

                switch (objekt)
                {
                    case null:
                        Console.WriteLine("Es gab einen Fehler!");
                        break;

                    case "quadrad":
                    case "q":
                        Console.Write("Wie lang ist die Seite \"a\" in cm:\t");
                        string massEingabe = Console.ReadLine();
                        int? aMaß = ZahlenPruefer(massEingabe);

                        if (aMaß == null)
                        {
                            Console.WriteLine("Es gab einen Fehler!");
                            break;
                        }
                                               
                        Quadrat quadrad = new Quadrat(aMaß);
                      
                        int? quadradFlächeErgebnis = quadrad.Fläche(aMaß); // fläche und umfang werden seperat als int deklariert, kommmt aber von der selben instanz
                        int? quadradUmfangErgebnis = quadrad.Umfang(aMaß); // datentyp speicherplatz = instanzname.eigenschaftname;

                        Console.WriteLine("Die Fläche des Quadrads beträgt: {0} cm²", quadradFlächeErgebnis); // ist danach richtig, der weg welches der wert geht, ist falsch
                        Console.WriteLine("Der Umfang des Quadrads beträgt: {0} cm³", quadradUmfangErgebnis);
                        break;

                    case "rechteck":
                    case "r":
                        Console.Write("Wie lang ist die Seite \"a\" in cm:\t");
                        massEingabe = Console.ReadLine();
                        aMaß = ZahlenPruefer(massEingabe);

                        Console.Write("Wie breit ist die Seite \"b\" in cm:\t");
                        massEingabe = Console.ReadLine();
                        int? bMaß = ZahlenPruefer(massEingabe);

                        if (aMaß == null || bMaß == null)
                        {
                            Console.WriteLine("Es gab einen Fehler!");
                            break;
                        }

                        Rechteck rechteck = new Rechteck(aMaß, bMaß);

                        int? rechteckFlächeErgebnis = rechteck.Fläche(aMaß, bMaß);
                        int? rechteckUmfangErgebnis = rechteck.Umfang(aMaß, bMaß);

                        Console.WriteLine("Die Fläche des Rechtecks beträgt: {0} cm²", rechteckFlächeErgebnis);
                        Console.WriteLine("Der Umfang des Rechtecks beträgt: {0} cm³", rechteckUmfangErgebnis);
                        break;

                    default:
                        Console.WriteLine("Bitte versuchen Sie nichts anderes einzugeben außer \"Quadrad\" oder \"Rechteck\"!");
                        break;
                }

                Console.WriteLine("Wollen Sie den Vorgang wiederholen?\t ja / nein:");
                wiederholung = Console.ReadLine().ToLower();

            } while (wiederholung == "ja" || wiederholung == "j");
        }

        static string Eingabe(string eingabe)
        {
            int zahlPruefer;

            if (string.IsNullOrEmpty(eingabe))
            {
                Console.WriteLine("Bitte geben Sie was ein.");
                return null;
            }

            bool istZahl = int.TryParse(eingabe, out zahlPruefer);

            if (istZahl)
            {
                Console.WriteLine("Geben Sie bitte keine Zahl ein.");
                return null;
            }

            return eingabe;
        }

        static int? ZahlenPruefer(string massEingabe)
        {
            int Maß;

            if (string.IsNullOrEmpty(massEingabe))
            {
                Console.WriteLine("Bitte geben Sie was ein.");
                return null;
            }

            bool istZahl = int.TryParse(massEingabe, out Maß);

            if (!istZahl)
            {
                Console.WriteLine("Geben Sie bitte eine Zahl ein.");
                return null;
            }

            return Maß;
        }
    }
}
