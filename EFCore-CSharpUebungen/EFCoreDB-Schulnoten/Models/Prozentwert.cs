using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreDB_Schulnoten.Models
{
    public class Prozentwert
    {
        public int ProzentwertID { get; set; }
        public decimal Note { get; set; } 

        public ICollection<Leistungsbewertung> Leistungsbewertung { get; set; } = null!;

        public int PunkteInProzentRechnen(int? punkte, int? maximalPunkte)
        {
            if(punkte == null || maximalPunkte == null)
            {
                return 1;
            }
            
            decimal prozent = (decimal)punkte / (decimal)maximalPunkte * 100;       
            return (int) Math.Round(prozent);
        }
    }       //Beispiel p=78, maxP=128, ergebnis=60.9375; mit Math.Round() ist es 61 Prozent!
}
