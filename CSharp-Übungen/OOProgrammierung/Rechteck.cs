using System;
using System.Collections.Generic;                            // Fläche: a x b             ist eine methode                                                           
using System.Linq;                                           // Umfang: (2 x a) + (2 x b) ist eine methode
using System.Text;
using System.Threading.Tasks;

namespace OOProgrammierung
{
    class Rechteck
    {
        public int? AMaß { get; private set; }
        public int? BMaß { get; private set; }
        
        
        public Rechteck(int? _aMaß, int? _bMaß)
        {
            AMaß = _aMaß;
            BMaß = _bMaß;
        }
        public int? Fläche (int? aMaß, int? bMaß)
        {
            int? rechteckFläche = aMaß * bMaß;
            return rechteckFläche;
        }
        public int? Umfang (int? aMaß, int? bMaß)
        {
            int? rechteckUmfang = 4 * (aMaß + bMaß);
            return rechteckUmfang;
        }
    }
}
