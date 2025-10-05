namespace EFCoreDB_Schulnoten.Models
{
    public class Lehrer : Person
    {
        public ICollection<Leistungsbewertung> Leistungsbewertung { get; set; } = null!;
    }
}
