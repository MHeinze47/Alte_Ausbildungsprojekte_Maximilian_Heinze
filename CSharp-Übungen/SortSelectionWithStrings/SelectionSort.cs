using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SortSelectionWithStrings
{
    internal class SelectionSort
    {
        public string[] StartSortSelection(string[] worte)
        {
            for (int i = 0; i < worte.Length - 1; i++)      //Der Index i sorgt von wo bis wo sortiert werden soll
            {
                int zeiger = i;                             //Der Index i wird dem zeiger zugewiesen
                for (int j = i + 1; j < worte.Length; j++)  //j beginnt rechts neben dem i
                {
                    if (VergleicheCharsZweierStrings(worte[j], worte[zeiger]) < 0) 
                    {                                       //Wenn Wert < 0, dann zweitesWort größer als erstesWort
                        zeiger = j;                         //Wenn worte[j] < worte[i], dann weise Index j dem zeiger zu
                    }
                }

                if (zeiger != i)                            // Wenn zeiger bewegt wurde, dann tausche worte[zeiger] mit worte[i]
                {
                    string temp = worte[i];
                    worte[i] = worte[zeiger];
                    worte[zeiger] = temp;           
                }
            }

            return worte;
        }

        static int VergleicheCharsZweierStrings(string erstesWort, string zweitesWort)
        {
            //int minWortLaenge = Math.Min(erstesWort.Length, zweitesWort.Length);      //Das würde alternativ gehen
            int minWortLaenge;
            if ((erstesWort.Length - zweitesWort.Length) < 0)
            {
                minWortLaenge = erstesWort.Length;
            }
            else
            {
                minWortLaenge = zweitesWort.Length;
            }
            
            for (int i = 0; i < minWortLaenge; i++)
            {
                if (erstesWort[i] != zweitesWort[i]) //Ist Char1 von Wort1 != Char1 von Wort2? Sind beide Buchstaben ungleich?
                {
                    int subtrahierterAsciiWert = erstesWort[i] - zweitesWort[i];
                    return subtrahierterAsciiWert;
                }
            }

            int subtrahierteWortLaenge = erstesWort.Length - zweitesWort.Length;
            return subtrahierteWortLaenge;          //Wenn keine Chars ungleich sind, dann wird die wortLänge beider Wörter subtrahiert
        }
    }
}
