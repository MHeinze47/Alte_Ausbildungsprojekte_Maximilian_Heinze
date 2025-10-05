using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatenbankVerbindungKisteVersion2
{
    class Kiste
    {
        public uint ID { get; private set; }
        public uint LaengeInCM { get; private set; }
        public uint BreiteInCM { get; private set; }
        public uint HoeheInCM { get; private set; }
        public uint VolumenInCM { get; private set; }

        public Kiste(uint id, uint laengeInCM, uint breiteInCM, uint hoeheInCM)
        {         
            ID = id;
            MasseAendern(laengeInCM, breiteInCM, hoeheInCM);          
        }

        private void MasseAendern(uint laengeInCM, uint breiteInCM, uint hoeheInCM) // Von private auf public? (Controllerzugriff - Update Operation)
        {
            LaengeInCM = laengeInCM;
            BreiteInCM = breiteInCM;
            HoeheInCM = hoeheInCM;
            VolumenInCM = LaengeInCM * BreiteInCM * HoeheInCM;
        }
    }
}
