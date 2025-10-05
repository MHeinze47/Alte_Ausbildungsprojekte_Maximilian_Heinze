using System;   // Er zählt die Häufigkeit von der Zahl 1 bis 6 beider Würfel zusammen. Die Summe möglicher Punkte (2 - 12) wird hier nicht gezählt.
                // Somit ist diese Lösung falsch. 
namespace WürfelVerteilung
{
    class Program 
    {
        static void Main(string[] args)
        {         
            Console.WriteLine("In dieser Simulation wird die Verteilung der Würfel gemessen."); 
            Console.WriteLine("Jeweils zwei Würfel pro Wurf werden geworfen. Es wird gemessen wie die Verteilung im Verhältnis miteinander steht (prozentual).");

            Häufigkeitsberechnung();
            Console.ReadKey();
        }

        static void Häufigkeitsberechnung()
        {
            double[] häufigkeitDerZahlVomErstenWürfel  = new double[6];
            double[] häufigkeitDerZahlVomZweitenWürfel = new double[6];
            double[] häufigkeitenBeiderWürfelZusammengezählt = new double[6];
            int insgesamtwürfe = 0;

            for (int wurf = 0; wurf < 100000; wurf++)
            {
                Würfel ersterWürfel = new Würfel();
                int zahlVomErstenWürfel = ersterWürfel.BestimmteZahl;
                Würfel zweiterWürfel = new Würfel();
                int zahlVomZweitenWürfel = zweiterWürfel.BestimmteZahl;

                switch(zahlVomErstenWürfel)
                {
                    case 1:
                        häufigkeitDerZahlVomErstenWürfel[0] += 1;
                        break;
                    case 2:
                        häufigkeitDerZahlVomErstenWürfel[1] += 1;
                        break;
                    case 3:
                        häufigkeitDerZahlVomErstenWürfel[2] += 1;
                        break;
                    case 4:
                        häufigkeitDerZahlVomErstenWürfel[3] += 1;
                        break;
                    case 5:
                        häufigkeitDerZahlVomErstenWürfel[4] += 1;
                        break;
                    case 6:
                        häufigkeitDerZahlVomErstenWürfel[5] += 1;
                        break;

                    default:
                        Console.WriteLine("Die Berechnung ist fehlerhaft. Versuchen Sie es erneut.");
                        break;
                }

                switch (zahlVomZweitenWürfel)
                {
                    case 1:
                        häufigkeitDerZahlVomZweitenWürfel[0] += 1;
                        break;
                    case 2:
                        häufigkeitDerZahlVomZweitenWürfel[1] += 1;
                        break;
                    case 3:
                        häufigkeitDerZahlVomZweitenWürfel[2] += 1;
                        break;
                    case 4:
                        häufigkeitDerZahlVomZweitenWürfel[3] += 1;
                        break;
                    case 5:
                        häufigkeitDerZahlVomZweitenWürfel[4] += 1;
                        break;
                    case 6:
                        häufigkeitDerZahlVomZweitenWürfel[5] += 1;
                        break;

                    default:
                        Console.WriteLine("Die Berechnung ist fehlerhaft. Versuchen Sie es erneut.");
                        break;
                }

                insgesamtwürfe++;
            }

            häufigkeitenBeiderWürfelZusammengezählt[0] = häufigkeitDerZahlVomErstenWürfel[0] + häufigkeitDerZahlVomZweitenWürfel[0];
            häufigkeitenBeiderWürfelZusammengezählt[1] = häufigkeitDerZahlVomErstenWürfel[1] + häufigkeitDerZahlVomZweitenWürfel[1];
            häufigkeitenBeiderWürfelZusammengezählt[2] = häufigkeitDerZahlVomErstenWürfel[2] + häufigkeitDerZahlVomZweitenWürfel[2];
            häufigkeitenBeiderWürfelZusammengezählt[3] = häufigkeitDerZahlVomErstenWürfel[3] + häufigkeitDerZahlVomZweitenWürfel[3];
            häufigkeitenBeiderWürfelZusammengezählt[4] = häufigkeitDerZahlVomErstenWürfel[4] + häufigkeitDerZahlVomZweitenWürfel[4];
            häufigkeitenBeiderWürfelZusammengezählt[5] = häufigkeitDerZahlVomErstenWürfel[5] + häufigkeitDerZahlVomZweitenWürfel[5];

            double[] prozentualeDifferenz = ProzentualesVerhältnis(häufigkeitenBeiderWürfelZusammengezählt, insgesamtwürfe);
            Ausgabe(prozentualeDifferenz, insgesamtwürfe);
        }

        static double[] ProzentualesVerhältnis(double[] häufigkeitenBeiderWürfelZusammengezählt, int insgesamtwürfe)
        {
            double[] prozentualeDifferenz = new double[6];

            prozentualeDifferenz[0] = (häufigkeitenBeiderWürfelZusammengezählt[0] / insgesamtwürfe) * 100;
            prozentualeDifferenz[1] = (häufigkeitenBeiderWürfelZusammengezählt[1] / insgesamtwürfe) * 100;
            prozentualeDifferenz[2] = (häufigkeitenBeiderWürfelZusammengezählt[2] / insgesamtwürfe) * 100;
            prozentualeDifferenz[3] = (häufigkeitenBeiderWürfelZusammengezählt[3] / insgesamtwürfe) * 100;
            prozentualeDifferenz[4] = (häufigkeitenBeiderWürfelZusammengezählt[4] / insgesamtwürfe) * 100;
            prozentualeDifferenz[5] = (häufigkeitenBeiderWürfelZusammengezählt[5] / insgesamtwürfe) * 100;

            return prozentualeDifferenz;
        }
        static void Ausgabe(double[] prozentualeDifferenz, int insgesamtwürfe)  
        {
            Console.WriteLine($"Es wurde momentan insgesamt {insgesamtwürfe} mal mit 2 Würel gleichzeitig geworfen.");
            Console.WriteLine($"Das prozentuale Verhältnis von Würfel 1 und Würfel 2 liegt von Punkt 1 {Math.Round(prozentualeDifferenz[0], 2)}%.");
            Console.WriteLine($"Das prozentuale Verhältnis von Würfel 1 und Würfel 2 liegt von Punkt 2 {Math.Round(prozentualeDifferenz[1], 2)}%.");
            Console.WriteLine($"Das prozentuale Verhältnis von Würfel 1 und Würfel 2 liegt von Punkt 3 {Math.Round(prozentualeDifferenz[2], 2)}%.");
            Console.WriteLine($"Das prozentuale Verhältnis von Würfel 1 und Würfel 2 liegt von Punkt 4 {Math.Round(prozentualeDifferenz[3], 2)}%.");
            Console.WriteLine($"Das prozentuale Verhältnis von Würfel 1 und Würfel 2 liegt von Punkt 5 {Math.Round(prozentualeDifferenz[4], 2)}%.");
            Console.WriteLine($"Das prozentuale Verhältnis von Würfel 1 und Würfel 2 liegt von Punkt 6 {Math.Round(prozentualeDifferenz[5], 2)}%.");
        }
    }
}
