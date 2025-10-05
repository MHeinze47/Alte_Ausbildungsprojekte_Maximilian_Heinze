namespace EFCoreDB_Schulnoten.Models
{
    public class Schueler : Person
    {
        public int KlasseID { get; set; }

        public Klasse Klasse { get; set; } = null!;
        public ICollection<Leistungsbewertung> Leistungsbewertung { get; set; } = null!;
    }
}
