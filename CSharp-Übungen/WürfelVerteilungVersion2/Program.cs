using System;

namespace WürfelVerteilungVersion2
{
    class Program
    {
        static void Main(string[] args)
        {
            Begrüßungstext();
            int würfeInsgesamt = Eingabeüberprüfung();
            int[] summeAllerMöglichenZahlen = Häufigkeitsberechnung(würfeInsgesamt);
            double[] prozentualesVerhältnis = Prozentberechnung(summeAllerMöglichenZahlen, würfeInsgesamt);
            Ausgabe(prozentualesVerhältnis);
        }

        static void Begrüßungstext()
        {
            Console.WriteLine("Das Programm wird die Verteilung der Summer von zwei Würfeln prozentual im Verhältnis ausgeben.");
            Console.Write("Es werden die Zahl 2 bis 12 berechnet. Es soll mindestens 100.000 mal geworfen werden. Wie oft möchten Sie würfeln? ");
        }

        static int Eingabeüberprüfung()
        {
            int würfeInsgesamt;
            do
            {
                string eingabe = Console.ReadLine();
                bool istZahl = int.TryParse(eingabe, out würfeInsgesamt);
                if (istZahl == false)
                {
                    Console.WriteLine("Es muss eine Zahl sein.");
                }
                else if (würfeInsgesamt < 100000)
                {
                    Console.WriteLine("Die Zahl muss mindestens 100.000 betragen.");
                }

            } while (würfeInsgesamt < 100000);

            return würfeInsgesamt;
        }

        static int[] Häufigkeitsberechnung(int würfeinsgesamt)
        {
            int[] summeBeiderWürfel = new int[11];

            for (int einzelnerWurf = 0; einzelnerWurf < würfeinsgesamt; einzelnerWurf++)
            {
                Würfel ersterWürfel  = new Würfel();
                int bestimmteZahlVomErstenWürfel  = ersterWürfel.BestimmteZahl;
                Würfel zweiterWürfel = new Würfel();
                int bestimmteZahlVomZweitenWürfel = zweiterWürfel.BestimmteZahl;

                switch(bestimmteZahlVomErstenWürfel + bestimmteZahlVomZweitenWürfel)
                {
                    case 2:
                        summeBeiderWürfel[0]++; 
                        break;
                    case 3:
                        summeBeiderWürfel[1]++; 
                        break;
                    case 4:
                        summeBeiderWürfel[2]++; 
                        break;
                    case 5:
                        summeBeiderWürfel[3]++; 
                        break;
                    case 6:
                        summeBeiderWürfel[4]++; 
                        break;
                    case 7:
                        summeBeiderWürfel[5]++; 
                        break;
                    case 8:
                        summeBeiderWürfel[6]++;
                        break;
                    case 9:
                        summeBeiderWürfel[7]++; 
                        break;
                    case 10:
                        summeBeiderWürfel[8]++;
                        break;
                    case 11:
                        summeBeiderWürfel[9]++;
                        break;
                    case 12:
                        summeBeiderWürfel[10]++; 
                        break;
                }
            }

            return summeBeiderWürfel;
        }

        static double[] Prozentberechnung(int[] summeAllerMöglichenZahlen, int insgesamtWürfe)
        {
            double[] prozentualesVerhältnis = new double[11];

            prozentualesVerhältnis[0]  = ((double) summeAllerMöglichenZahlen[0]  / insgesamtWürfe) * 100;
            prozentualesVerhältnis[1]  = ((double) summeAllerMöglichenZahlen[1]  / insgesamtWürfe) * 100;
            prozentualesVerhältnis[2]  = ((double) summeAllerMöglichenZahlen[2]  / insgesamtWürfe) * 100;
            prozentualesVerhältnis[3]  = ((double) summeAllerMöglichenZahlen[3]  / insgesamtWürfe) * 100;
            prozentualesVerhältnis[4]  = ((double) summeAllerMöglichenZahlen[4]  / insgesamtWürfe) * 100;
            prozentualesVerhältnis[5]  = ((double) summeAllerMöglichenZahlen[5]  / insgesamtWürfe) * 100;
            prozentualesVerhältnis[6]  = ((double) summeAllerMöglichenZahlen[6]  / insgesamtWürfe) * 100;
            prozentualesVerhältnis[7]  = ((double) summeAllerMöglichenZahlen[7]  / insgesamtWürfe) * 100;
            prozentualesVerhältnis[8]  = ((double) summeAllerMöglichenZahlen[8]  / insgesamtWürfe) * 100;
            prozentualesVerhältnis[9]  = ((double) summeAllerMöglichenZahlen[9]  / insgesamtWürfe) * 100;
            prozentualesVerhältnis[10] = ((double) summeAllerMöglichenZahlen[10] / insgesamtWürfe) * 100;

            return prozentualesVerhältnis;
        }

        static void Ausgabe(double[] prozentualesVerhältnis)
        {
            Console.WriteLine($"Das prozentuale Verhältnis beider Würfel von 100.000 Würfen liegt bei der Summe 2 \t{Math.Round(prozentualesVerhältnis[0], 2)}%.");
            Console.WriteLine($"Das prozentuale Verhältnis beider Würfel von 100.000 Würfen liegt bei der Summe 3 \t{Math.Round(prozentualesVerhältnis[1], 2)}%.");
            Console.WriteLine($"Das prozentuale Verhältnis beider Würfel von 100.000 Würfen liegt bei der Summe 4 \t{Math.Round(prozentualesVerhältnis[2], 2)}%.");
            Console.WriteLine($"Das prozentuale Verhältnis beider Würfel von 100.000 Würfen liegt bei der Summe 5 \t{Math.Round(prozentualesVerhältnis[3], 2)}%.");
            Console.WriteLine($"Das prozentuale Verhältnis beider Würfel von 100.000 Würfen liegt bei der Summe 6 \t{Math.Round(prozentualesVerhältnis[4], 2)}%.");
            Console.WriteLine($"Das prozentuale Verhältnis beider Würfel von 100.000 Würfen liegt bei der Summe 7 \t{Math.Round(prozentualesVerhältnis[5], 2)}%.");
            Console.WriteLine($"Das prozentuale Verhältnis beider Würfel von 100.000 Würfen liegt bei der Summe 8 \t{Math.Round(prozentualesVerhältnis[6], 2)}%.");
            Console.WriteLine($"Das prozentuale Verhältnis beider Würfel von 100.000 Würfen liegt bei der Summe 9 \t{Math.Round(prozentualesVerhältnis[7], 2)}%.");
            Console.WriteLine($"Das prozentuale Verhältnis beider Würfel von 100.000 Würfen liegt bei der Summe 10 \t{Math.Round(prozentualesVerhältnis[8], 2)}%.");
            Console.WriteLine($"Das prozentuale Verhältnis beider Würfel von 100.000 Würfen liegt bei der Summe 11 \t{Math.Round(prozentualesVerhältnis[9], 2)}%.");
            Console.WriteLine($"Das prozentuale Verhältnis beider Würfel von 100.000 Würfen liegt bei der Summe 12 \t{Math.Round(prozentualesVerhältnis[10], 2)}%.");
        
            double überprüfungswertVon100Prozent = 0;
            for (int i = 0; i < 11; i++)
            {
                überprüfungswertVon100Prozent += prozentualesVerhältnis[i];
            }
            Console.WriteLine($"                                                                                   \t{überprüfungswertVon100Prozent}%");

            Console.ReadKey();
        }
    }
}
