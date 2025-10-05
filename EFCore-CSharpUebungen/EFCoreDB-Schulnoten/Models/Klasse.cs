using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreDB_Schulnoten.Models
{
    public class Klasse
    {
        [Key]
        public int KlasseID { get; set; }
        [Column(TypeName = "varchar(40)")]
        public string Klassenname { get; set; } = null!;

        public ICollection<Schueler> Schueler { get; set; } = null!;
    }
}
