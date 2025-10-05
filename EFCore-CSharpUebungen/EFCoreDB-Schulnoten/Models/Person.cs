using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreDB_Schulnoten.Models
{
    public abstract class Person
    {
        [Key]
        [Column(Order = 0)]
        public int PersonID { get; set; }
        [Column(Order = 1)]
        public string Nachname { get; set; } = null!;
        [Column(Order = 2)]
        public string Vorname { get; set; } = null!;
        [Column(Order = 3)]
        public DateTime Geburtsdatum { get; set; }
        [Column(Order = 4)]
        public string? Email { get; set; }
    }
}
