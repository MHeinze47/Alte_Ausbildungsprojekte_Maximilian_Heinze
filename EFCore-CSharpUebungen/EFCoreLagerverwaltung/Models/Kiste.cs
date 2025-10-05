using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreLagerverwaltung.Models
{
    public class Kiste
    {
        public int Id { get; set; }

        [Column(TypeName = "decimal(38, 2)")]
        public decimal Breite { get; set; }
        [Column(TypeName = "decimal(38, 2)")]
        public decimal Laenge { get; set; }
        [Column(TypeName = "decimal(38, 2)")]
        public decimal Hoehe { get; set; }
        [Column(TypeName = "decimal(38, 2)")]
        public decimal Volumen { get; set; }

        public Kiste() { }

        public Kiste(decimal _breite, decimal _laenge, decimal _hoehe)
        {
            MasseAendern(_breite, _laenge, _hoehe);
        }

        public void MasseAendern(decimal _breite, decimal _laenge, decimal _hoehe)
        {
            Breite = Math.Round(_breite, 2) ;
            Laenge = Math.Round(_laenge, 2);
            Hoehe = Math.Round(_hoehe, 2);
            Volumen = _breite * _laenge * _hoehe;
            Volumen = Math.Round(Volumen, 2);
        }

        public override string ToString()
        {
            return $"ID:\t\t{Id} \nBreite:\t\t{Breite:n2} cm \nLänge:\t\t{Laenge:n2} cm \nHöhe:\t\t{Hoehe:n2} cm \nVolumen:\t{Volumen:n2} cm³\n";
        }
    }
}

