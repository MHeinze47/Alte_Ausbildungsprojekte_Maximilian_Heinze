using SortSelectionWithStrings;
using System;
class Program
{
    public static void Main(string[] args)
    {
        string[] unsortierteWoerter = new string[6];
        unsortierteWoerter = ["HBCD", "HBCC", "HBCc", "HBCCC", "hbcd"];

        foreach (string zufälligesWort in unsortierteWoerter)
        {
            Console.Write($"{zufälligesWort} ");
        }

        Console.WriteLine();
        SelectionSort s = new SelectionSort();
        string[] sortierteWoerter = s.StartSortSelection(unsortierteWoerter);

        foreach (string sortiertesWort in sortierteWoerter)
        {
            Console.Write($"{sortiertesWort} ");
        }

        Console.ReadKey();
    }
}