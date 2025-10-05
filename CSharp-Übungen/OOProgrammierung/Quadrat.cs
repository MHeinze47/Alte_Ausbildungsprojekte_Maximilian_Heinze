using System;
using System.Collections.Generic;                                // Fläche: a x a ist eine methode                                                                 
using System.Linq;                                               // Umfang: 4 x a ist eine Methode
using System.Text;
using System.Threading.Tasks;

namespace OOProgrammierung
{
    class Quadrat
    {
        public int? AMaß { get; private set; }
        public Quadrat(int? _aMaß) //erstellen von einer instanz gibt man direkt schon einen wert
        {
             AMaß = _aMaß;            
        }

        public int? Fläche (int? aMaß)
        {            
            int? quadradFläche = 2 * aMaß;
            return quadradFläche;
        }
        public int? Umfang (int? aMaß)
        {           
            int? quadradUmfang = 4 * aMaß;
            return quadradUmfang;
        }
    }
}
