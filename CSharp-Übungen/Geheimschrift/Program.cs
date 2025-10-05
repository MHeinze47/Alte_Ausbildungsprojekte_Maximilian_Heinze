using System;
using System.Linq;
using Lösungsschlüssel;

namespace Geheimschrift
{
    class Program
    {
        static void Main(string[] args)
        {
            AuflistungDerZugewiesenenZeichen aufzählungAllerZeichen = new AuflistungDerZugewiesenenZeichen();

            Console.WriteLine("Willkommen beim Dekodierer. Was wollen Sie tuen? \"verschlüsseln\" oder \"entschlüsseln\"?");
            string eingabe;
            do
            {
                eingabe = Console.ReadLine().ToLower();
                switch (eingabe)
                {
                    case "verschlüsseln":
                    case "v":
                        EingabeVerschlüsseln(aufzählungAllerZeichen);
                        break;

                    case "entschlüsseln":
                    case "e":
                        EingabeEntschlüsseln(aufzählungAllerZeichen);
                        break;

                    default:
                        Console.WriteLine("Um das Programm zu schließen, können Sie \"beenden\" schreiben.");
                        break;
                }

            } while (eingabe != "beenden");
        }

        static void EingabeVerschlüsseln(AuflistungDerZugewiesenenZeichen aufzählungAllerZeichen)
        {
            Console.WriteLine("Was möchten Sie verschlüsseln? Geben Sie bitte was ein: ");
            string eingabe = Console.ReadLine();
            char[] einzelneZeichen = eingabe.ToCharArray();

            foreach (char bestimmtesZeichenAusEingabe in einzelneZeichen)
            {
                char verschlüsseltesZeichen = aufzählungAllerZeichen.zugewiesendeZeichen
                    .Where(i => i.BestimmtesZeichen == bestimmtesZeichenAusEingabe)
                    .Select(i => i.VerschlüsseltesZeichen)
                    .Single();

                Console.Write(verschlüsseltesZeichen);
            }

            Console.WriteLine("\nFunktion ist abgeschlossen.");
        }

        static void EingabeEntschlüsseln(AuflistungDerZugewiesenenZeichen aufzählungAllerZeichen)
        {
            Console.WriteLine("Was möchten Sie entschlüsseln? Geben Sie bitte was ein: ");
            string eingabe = Console.ReadLine();
            char[] einzelneZeichen = eingabe.ToCharArray();

            foreach (char bestimmtesZeichenAusEingabe in einzelneZeichen)
            {
                char bestimmtesZeichen = aufzählungAllerZeichen.zugewiesendeZeichen
                    .Where(i => i.VerschlüsseltesZeichen == bestimmtesZeichenAusEingabe)
                    .Select(i => i.BestimmtesZeichen)
                    .Single();

                Console.Write(bestimmtesZeichen);
            }

            Console.WriteLine("\nFunktion ist abgeschlossen.");
        }
    }
}
