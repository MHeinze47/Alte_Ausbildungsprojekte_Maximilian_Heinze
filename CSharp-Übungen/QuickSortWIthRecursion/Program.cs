using QuickSortWIthRecursion;

Random r = new Random();
int[] zufälligeZahlenfolge = new int[6];
for (int i = 0; i < zufälligeZahlenfolge.Length; i++)
{
    zufälligeZahlenfolge[i] = r.Next(0, 100);
}

foreach (int zufälligeZahl in zufälligeZahlenfolge)
{
    Console.Write($"{zufälligeZahl} ");
}

Console.WriteLine();
Sort s = new Sort();
int[] sortierteZahlenfolge = s.QuickSort(zufälligeZahlenfolge);

foreach(int sortierteZahl in sortierteZahlenfolge)
{
    Console.Write($"{sortierteZahl} ");
}

Console.ReadKey();