using System;

namespace Harshad_Zahlen
{
    class HarshadZahl
    {
        static void Main(string[] args)
        {
            for (int i = 1; i <= 100; i++)
            {
                string zahlKonvertierung = i.ToString();
                int[] einzelZiffer = new int[3];

                string zahlInZifferZerlegt = zahlKonvertierung.Substring(0, 1);
                einzelZiffer[0] = int.Parse(zahlInZifferZerlegt);

                if (i >= 10)
                {
                    zahlInZifferZerlegt = zahlKonvertierung.Substring(1, 1);
                    einzelZiffer[1] = int.Parse(zahlInZifferZerlegt);
                }

                if (i == 100)
                {
                    zahlInZifferZerlegt = zahlKonvertierung.Substring(2, 1);
                    einzelZiffer[2] = int.Parse(zahlInZifferZerlegt);
                }

                int quersummer = einzelZiffer[0] + einzelZiffer[1] + einzelZiffer[2];
                int rest = i % quersummer;
                if (rest == 0)
                {
                    Console.WriteLine(i);
                }
            }

            Console.ReadKey();
        }
    }
}
