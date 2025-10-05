using System;

namespace LagerverwaltungVersion2
{
    public class Kiste
    {
        public uint? ID { get; private set; }
        public uint? Breite { get; private set; }
        public uint? Laenge { get; private set; }
        public uint? Hoehe { get; private set; }
        public uint? Volumen { get; private set; }

        public Kiste(uint? _id, uint? _breite, uint? _laenge, uint? _hoehe)
        {
            ID = _id;
            MasseAendern(_breite, _laenge, _hoehe);
        }

        public void MasseAendern(uint? _breite, uint? _laenge, uint? _hoehe)
        {
            Breite = _breite;
            Laenge = _laenge;
            Hoehe = _hoehe;
            Volumen = _breite * _laenge * _hoehe;
        }

        public override string ToString()
        {
            return $"ID:\t\t{ID} \nBreite:\t\t{Breite} \nLänge:\t\t{Laenge} \nHöhe:\t\t{Hoehe} \nVolumen:\t{Volumen}\n";
        }
    }
}
