using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lagerverwaltung
{
    public class Kiste
    {
        public byte ID { get; private set; }
        public double Breite { get; private set; }
        public double Laenge { get; private set; }
        public double Hoehe { get; private set; }
        public double Volumen { get; private set; }

        public Kiste(byte _id, double _breite, double _laenge, double _hoehe)
        {
            ID = _id;
            MasseAendern(_breite, _laenge, _hoehe);          
        }

        public void MasseAendern(double _breite, double _laenge, double _hoehe)
        {
            Breite = Math.Round(_breite, 2);
            Laenge = Math.Round(_laenge, 2);
            Hoehe = Math.Round(_hoehe, 2);
            Volumen = _breite * _laenge * _hoehe;
            Volumen = Math.Round(Volumen, 2);
        }

        public override string ToString()
        {
            return $"ID:\t\t{ID} \nBreite:\t\t{Breite} cm \nLänge:\t\t{Laenge} cm \nHöhe:\t\t{Hoehe} cm \nVolumen:\t{Volumen} cm³\n";
        }
    }
}
