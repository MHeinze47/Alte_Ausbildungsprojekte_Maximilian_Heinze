using System;

namespace Kupfermünze
{
    internal class Kupfermuenze
    {
        private static void Main(string[] args)
        {
            bool wiederholen = false;

            do
            {
                int zahl;

                Console.WriteLine("Gib ein Centbetrag ein: ");
                string eingabe = Console.ReadLine();

                bool istZahl = int.TryParse(eingabe, out zahl);

                if (!istZahl)
                {
                    Console.WriteLine("Bitte geben sie nur Zahlenkette ein!");
                    wiederholen = true;
                }
                else
                {
                    int anzahlVonMuenze5;
                    int muenze5 = zahl % 5;
                    int anzahlVonMuenze2;
                    int muenze2 = muenze5 % 2;
                    int anzahlVonMuenze1;
                    int muenze1 = muenze2 % 1;

                    if (muenze5 == 0)
                    {
                        anzahlVonMuenze5 = zahl / 5;
                        Console.WriteLine($"Es sind {anzahlVonMuenze5} Kupfermünzen");
                    }
                    else if (muenze2 == 0)
                    {
                        anzahlVonMuenze2 = muenze5 / 2;
                        anzahlVonMuenze5 = zahl / 5;
                        Console.WriteLine($"Es sind {anzahlVonMuenze5 + anzahlVonMuenze2} Kupfermünzen");
                    }
                    else if (muenze1 == 0)
                    {
                        anzahlVonMuenze1 = muenze2 / 1;
                        anzahlVonMuenze2 = muenze5 / 2;
                        anzahlVonMuenze5 = zahl / 5;
                        Console.WriteLine($"Es sind {anzahlVonMuenze5 + anzahlVonMuenze2 + anzahlVonMuenze1} Kupfermünzen");
                    }

                    Console.WriteLine("Willst du eine erneute Eingabe? Wenn ja, geben sie 'JA' ein! Ansonsten irgendeine Eingabe");
                    string eingabeWiederholen = Console.ReadLine();

                    if (eingabeWiederholen == "JA")
                    {
                        wiederholen = true;
                    }
                    else
                    {
                        wiederholen = false;
                    }
                }

            } while (wiederholen == true);
            Console.ReadKey();
        }
    }
}