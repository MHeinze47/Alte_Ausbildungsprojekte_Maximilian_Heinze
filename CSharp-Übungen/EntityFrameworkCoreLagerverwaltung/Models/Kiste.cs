using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EntityFrameworkCoreLagerverwaltung.Models
{
    public class Kiste
    {
        public int Id { get; set; }

        [Column(TypeName = "decimal(6, 2)")]
        public decimal Breite { get; set; }
        [Column(TypeName = "decimal(6, 2)")]
        public decimal Laenge { get; set; }
        [Column(TypeName = "decimal(6, 2)")]
        public decimal Hoehe { get; set; }
        [Column(TypeName = "decimal(6, 2)")]
        public decimal Volumen { get; set; }
    }
}