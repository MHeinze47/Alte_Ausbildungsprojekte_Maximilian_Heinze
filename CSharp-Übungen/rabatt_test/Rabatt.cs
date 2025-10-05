using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rabatt_test
{
    public class Rabatt
    {
        public double BerechneRabatt(double bestellwert)
        {
            //Für 1000, 2000, 3000, 4000, ... usw. EUR Bestellwert, jeweils Prozente
            int[] rabattWerte = new int[] { 1, 2, 5, 9, 20 };

            if (bestellwert < 5000)
                return 0;
            else
            {
                int rabattStaffel = (int)bestellwert % 1000;
                return bestellwert * rabattWerte[rabattStaffel];
            }
        }        

        public bool RabattBedarfGenehmigung(double rabattInProzent)
        {
            if (rabattInProzent > 30)
                return true;
            else
                return false;
        }
    }
}
