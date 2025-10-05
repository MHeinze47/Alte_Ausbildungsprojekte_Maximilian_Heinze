using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SomeCars
{
    internal class PKW : Fahrzeug
    {
        private int _anzahlSitzplaetze;
        public int AnzahlSitzplaetze
        {
            get 
            { return _anzahlSitzplaetze; }
            set
            { _anzahlSitzplaetze = value; }            
        }

        public PKW(int sitzanzahl)
            : base(1992, "Blau")
        {
            AnzahlSitzplaetze = sitzanzahl;
        }

        
    }
}
