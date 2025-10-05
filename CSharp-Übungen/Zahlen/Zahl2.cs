using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zahlen
{
    class Zahl2 : Zahl1
    {
        public Zahl2()
            : base(5)
        {
            Console.WriteLine();
        }
        public void Eingabe (int i)
        {
            this.wert = i;
        }
    }
}
