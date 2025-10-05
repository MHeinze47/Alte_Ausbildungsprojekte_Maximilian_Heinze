using System;

namespace OsternErmitteln
{
    class Program
    {
        static void Main(string[] args)
        {
            bool zahlpruefer;
            int jahreszahl;
            Console.WriteLine("Ostern ermitteln - Die Osterformel gilt für die Jahre 1583 bis 8202.");
            Console.Write("Geben Sie ihr gewünschtes Jahr ein, um den Ostersonntag zu ermitteln: ");

            do
            {
                string eingabe = Console.ReadLine();
                zahlpruefer = int.TryParse(eingabe, out jahreszahl); 

                if (jahreszahl <= 1582)
                {
                    Console.WriteLine("Diese Jahreszahl gilt nicht.");
                    zahlpruefer = false;
                }
                if (jahreszahl >= 8203)
                {
                    Console.WriteLine("Diese Jahreszahl gilt nicht.");
                    zahlpruefer = false;
                }

            } while (zahlpruefer == false);

            DateTime ostertermin = Osterformel(jahreszahl);

            Console.WriteLine($"Der Ostersonntag ist am {ostertermin}.");
            Console.ReadKey();
        }

        static DateTime Osterformel (int jahreszahl)
        {
            int a = jahreszahl % 19;
            int b = jahreszahl % 4;
            int c = jahreszahl % 7;
            int m = (8 * (jahreszahl / 100) / 13) / 25 - 2;
            int s = (jahreszahl / 100) - (jahreszahl / 400) - 2;
            int M = (15 + s - m) % 30;
            int N = (6 + s) % 7;
            int d = (M + 19 * a) % 30;
            int D;

            switch (d)
            {
                case 29:
                    D = 28;
                    break;

                case 28:
                    if (a >= 11)
                    {
                        D = 27;
                    }
                    else
                    {
                        D = d;
                    }
                    break;

                default:
                    D = d;
                    break;
            }

            int e = (2 * b + 4 * c + 6 * D + N) % 7;

            DateTime kurzVorOsternDatum = new DateTime(jahreszahl, 3, 21);
            DateTime ostertermin = kurzVorOsternDatum.AddDays(D + e + 1);

            return ostertermin;
        }
    }
}
