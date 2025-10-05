using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zahlen
{
    class Zahl1
    {
        protected int wert;
        public Zahl1 (int wert)
        {

        }
        public void Ausgabe()
        {
            Console.WriteLine(this.wert);
        }
    }
}
