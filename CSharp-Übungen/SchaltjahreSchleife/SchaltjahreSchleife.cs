using System;

namespace SchaltjahreSchleife
{
    //"Hier werden alle Schaltjahre des 20. und des 21. Jahrhunderts in einer Schleife ausgegeben:"
    class SchaltjahreSchleife
    {
        static void Main(string[] args)
        {
            int jahreszahl = 1900;

            Console.WriteLine("Hier werden alle Schaltjahre des 20.und des 21.Jahrhunderts in einer Schleife ausgegeben:\n");

            while (jahreszahl <= 2100)
            {
            
                int rest = jahreszahl % 4;   // Rest soll geprüft werden
                bool kannSchaltjahr = (rest == 0);   
                if (kannSchaltjahr)
                {
                    rest = jahreszahl % 100;
                    kannSchaltjahr = (rest != 0);

                    if (kannSchaltjahr)
                    {
                        Console.WriteLine(jahreszahl);
                    }
                    else if (jahreszahl % 400 == 0)   //kannSchaltjahr = jahreszahl % 400 == 0;
                    {
                        Console.WriteLine(jahreszahl);
                    }
                }
                //Die Jahreszahl wird um 1 erhöht (überschrieben)
                jahreszahl++;
            }
          
            Console.ReadKey();  

        }
    }
}
