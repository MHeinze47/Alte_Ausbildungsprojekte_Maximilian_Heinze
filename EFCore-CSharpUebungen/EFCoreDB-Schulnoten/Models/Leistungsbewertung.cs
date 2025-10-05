using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreDB_Schulnoten.Models
{
    public class Leistungsbewertung
    {
        public int LeistungsbewertungID { get; set; }
        public int? Punkte { get; set; }
        public int MaximalPunkte { get; set; }
        public string Leistungsart { get; set; } = null!;
        public DateTime Erfassungsdatum { get; set; }
        public int ProzentwertID { get; set; }
        public int FachID { get; set; }
        public int SchuelerID { get; set; }
        public int LehrerID { get; set; }

        public Prozentwert Prozentwert { get; set; } = null!;
        public Fach Fach { get; set; } = null!;
        public Schueler Schueler { get; set; } = null!;
        public Lehrer Lehrer { get; set; } = null!;
    }
}
