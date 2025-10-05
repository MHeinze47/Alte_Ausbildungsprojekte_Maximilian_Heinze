using System;

namespace AutoKaufen
{
    class Besitzer
    {      
        public string Vorname { get; private set; }
        public string Nachname { get; private set; }
        public DateTime Geburtsdatum { get; private set; }
        public Auto GekauftesAuto { get; private set; }

        public Besitzer(string vorname, string nachname, string geburtsdatum)
        {           
            Vorname = vorname;
            Nachname = nachname;
            ErwachsenAlterPrüfen(geburtsdatum);
        }

        public void ErwachsenAlterPrüfen(string geburtsdatum)
        {
            DateTime istGeburtsdatum;
            DateTime heutigesDatum = DateTime.Today;

            bool datumsPruefer = DateTime.TryParse(geburtsdatum, out istGeburtsdatum);
            if (datumsPruefer == false)
            {
                Console.WriteLine($"Die Eingabe {geburtsdatum} ist leider nicht erlaubt. Geben Sie das Geburtsdatum wiefolgt ein: \"tt.MM.jjjj\".");
                return;
            }

            TimeSpan DifferenzInTagen = heutigesDatum - istGeburtsdatum;
            int alter = DifferenzInTagen.Days / 365;

            if (alter >= 17)
            {
                Geburtsdatum = istGeburtsdatum;
                Console.WriteLine($"Das Geburtsdatum {Geburtsdatum} wurde erfolgreich auf Ihr Führerschein überschrieben.");
            }
            else if (alter > 7)
            {
                Geburtsdatum = istGeburtsdatum;
                Console.WriteLine($"Sie sind zu jung, um zu fahren. Aber dürfen sich ein Auto kaufen.");
            }
            else
            {
                Console.WriteLine("Sie sind zu jung, um zu fahren.");
            }          
        }

        public void BesitzerErhältAuto(Auto gekauftesAuto)
        {
            GekauftesAuto = gekauftesAuto;
        }
    }
}
