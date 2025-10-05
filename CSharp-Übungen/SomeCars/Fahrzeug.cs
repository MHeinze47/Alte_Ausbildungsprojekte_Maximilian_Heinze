using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SomeCars
{
    internal class Fahrzeug
    {
        private int _aktuelleGeschwindigkeit;
        public int Baujahr { get; set; }
        public string Farbe { get; set; }

        public int Geschwindigkeit
        {
            get
            { return _aktuelleGeschwindigkeit; }
            
            set
            {
                if (value > 200)
                    value = 200;
                _aktuelleGeschwindigkeit = value;
            }
        }

        public void BaujahrAnzeigen()
        {
            Console.WriteLine(Baujahr);
        }

        public void FarbeAnzeigen()
        {
            Console.WriteLine(Farbe);
        }

        public Fahrzeug(int baujahr, string farbe)
        {
        }
    }
}
