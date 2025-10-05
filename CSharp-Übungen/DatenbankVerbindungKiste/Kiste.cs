using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatenbankVerbindungKiste
{
    class Kiste
    {
        public int ID { get; private set; }
        public double LaengeInCM { get; private set; }
        public double BreiteInCM { get; private set; }
        public double HoeheInCM { get; private set; }
        public double VolumenInCM { get; private set; }

        public Kiste(int id, double laengeInCM, double breiteInCM, double hoeheInCM)
        {
            ID          = id;
            LaengeInCM  = laengeInCM;
            BreiteInCM  = breiteInCM;
            HoeheInCM   = hoeheInCM;
            VolumenInCM = LaengeInCM * BreiteInCM * HoeheInCM;
        }
    }
}