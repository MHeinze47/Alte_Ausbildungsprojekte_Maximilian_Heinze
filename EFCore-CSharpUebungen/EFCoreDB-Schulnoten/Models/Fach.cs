using System.ComponentModel.DataAnnotations;

namespace EFCoreDB_Schulnoten.Models
{
    public class Fach
    {
        [Key]
        public int FachID { get; set; }
        public string Bezeichnung { get; set; } = null!;

        public ICollection<Leistungsbewertung> Leistungsbewertung { get; set; } = null!;
    }
}
