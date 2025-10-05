using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace QuickSortWIthRecursion
{
    public class QuickSort
    {
        public int[] StartQuickSort(int[] zahlenfolge, int linkerIndex = 0, int rechterIndex = 0)
        {
            if(rechterIndex == 0)
            {
                rechterIndex = zahlenfolge.Length - 1;
            }

            int i = linkerIndex;
            int j = rechterIndex;
            int pivot = zahlenfolge[linkerIndex];

            while (i <= j)
            {
                while (zahlenfolge[i] < pivot)
                {
                    i++;
                }

                while (zahlenfolge[j] > pivot)
                {
                    j--;
                }

                if (i <= j)
                {
                    int temp = zahlenfolge[i];
                    zahlenfolge[i] = zahlenfolge[j];
                    zahlenfolge[j] = temp;
                    i++;
                    j--;
                }
            }

            if (linkerIndex < j)
            {
                StartQuickSort(zahlenfolge, linkerIndex, j);     // "j" wird zu "rechterIndex"; linkerIndex bleibt gleich
            }

            if (i < rechterIndex)
            {
                StartQuickSort(zahlenfolge, i, rechterIndex);    // "i" wird zu "linkerIndex"; rechterIndex bleibt gleich
            }

            return zahlenfolge;
        }
    }
}