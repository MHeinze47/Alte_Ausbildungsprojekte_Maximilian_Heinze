using EFCoreDB_Schulnoten.Data;
using EFCoreDB_Schulnoten.Models;
using Microsoft.EntityFrameworkCore;

internal class Program
{
    private static void Main(string[] args)
    {        
        EFCoreDB_SchulnotenContext context = new EFCoreDB_SchulnotenContext();

        var query = context.Leistungsbewertung
                    .Where(l => l.ProzentwertID > 1);

        var ergebnis = query
            .Include(p => p.Prozentwert)
            .Include(f => f.Fach)
            .Include(s => s.Schueler)
            .Include(l => l.Lehrer)
            .ToList();

        if(ergebnis != null)
        {
            foreach (var e in ergebnis)
            {     
                Console.WriteLine($"Schueler:       {e.Schueler.Vorname} {e.Schueler.Nachname}");
                Console.WriteLine($"Lehrer:         {e.Lehrer.Vorname} {e.Lehrer.Nachname}");
                Console.WriteLine($"Punkte:         {e.Punkte}");
                Console.WriteLine($"MaximalPunkte:  {e.MaximalPunkte}");
                Console.WriteLine($"Prozentwert:    {e.Prozentwert.ProzentwertID}");
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine($"Note:           {e.Prozentwert.Note}");
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine($"Fach:           {e.Fach.Bezeichnung}");
                Console.WriteLine($"Leistungsart:   {e.Leistungsart}");
                Console.WriteLine();
            }
        }

        /*        
        Prozentwert p = new Prozentwert();

        int punkte = 78;
        int maxPunkte = 128;

        var neueBewertung = new Leistungsbewertung()
        {
            Punkte = punkte,
            MaximalPunkte = maxPunkte,
            Erfassungsdatum = new DateTime(2024, 08, 20),
            Leistungsart = "Test",
            Fach = context.Fach.First(),
            Lehrer = context.Lehrer.First(),
            Schueler = context.Schueler.First(),
            ProzentwertID = p.PunkteInProzentRechnen(punkte, maxPunkte)
        };

        context.Add(neueBewertung);
       
        context.SaveChanges();
             
        ////////////////////////////////////////////////////////////////////////////////////

        var notenschluesselQuery = from lb in context.Leistungsbewertung
                                   join lehrer in context.Lehrer
                                   on lb.LehrerID equals lehrer.PersonID
                                   join notenschl in context.Prozentwert
                                   on lb.ProzentwertID equals notenschl.ProzentwertID
                                   join fach in context.Fach
                                   on lb.FachID equals fach.FachID
                                   select lb;
                                   //select new
                                   //{
                                   //    lb.Punkte,
                                   //    lb.Notenart,
                                   //    TestNote = notenschl.Note,
                                   //    lb.Erfassungsdatum,
                                   //    LehrerVorname = lehrer.Vorname,
                                   //    LehrerNachname = lehrer.Nachname,
                                   //    fach.Fachbezeichnung,
                                   //    Lehrer = fach.Lehrer.First()
                                   //}
                                   ;

        var ergebnis = notenschluesselQuery
            .Include(i => i.Prozentwert)
            .Include(i => i.Lehrer)
            .Include(i => i.Fach)
            .FirstOrDefault();
        if (ergebnis != null)
        {
            Console.WriteLine($"Punkte: {ergebnis.Punkte}");
            Console.WriteLine($"Notenart: {ergebnis.Leistungsart}");
            Console.WriteLine($"Testnote: {ergebnis.Prozentwert.Note}");
            Console.WriteLine($"Erfassungsdatum: {ergebnis.Erfassungsdatum}");
            Console.WriteLine($"LehrerVorname: {ergebnis.Lehrer.Vorname}");
            Console.WriteLine($"LehrerNachname: {ergebnis.Lehrer.Nachname}");
            Console.WriteLine($"Fachbezeichnung: {ergebnis.Fach.Fachbezeichnung}");
            Console.WriteLine($"FachLehrer: {ergebnis.Lehrer.Nachname}");
            Console.WriteLine();
        }
        else
        {
            Console.WriteLine("nichts gefunden");
        }

        //////////////////////////////////////////////////////////////////////////////////

        var schuelerID = 8;

        var schuelerQuery = from leistungsbewertung in context.Leistungsbewertung
                            join schueler in context.Schueler
                            on leistungsbewertung.SchuelerID equals schueler.PersonID
                            where leistungsbewertung.SchuelerID == schuelerID
                            select new
                            {
                                leistungsbewertung.Punkte,
                                SchuelerVorname = schueler.Vorname,
                                SchuelerName = schueler.Nachname,
                                leistungsbewertung.Leistungsart,
                                leistungsbewertung.Erfassungsdatum
                            };

        var ergebnis2 = schuelerQuery.FirstOrDefault();
        if (ergebnis2 != null)
        {
            Console.WriteLine($"Punkte: {ergebnis2.Punkte}");
            Console.WriteLine($"Notenart: {ergebnis2.Leistungsart}");
            Console.WriteLine($"SchuelerVorname: {ergebnis2.SchuelerVorname}");
            Console.WriteLine($"SchuelerNachname: {ergebnis2.SchuelerName}");
            Console.WriteLine($"Erfassungsdatum: {ergebnis2.Erfassungsdatum}");
        }
        else
        {
            Console.WriteLine("nichts gefunden");
        }*/
    }
}


/*
var klasse = context.Klasse.First();
Schueler schueler = new Schueler()
{
    Nachname = "Heinze",
    Vorname = "Maximilian",
    Geburtsdatum = new DateTime(2001, 07, 04),
    Email = "maximilian.heinze@clics.de",
    Klasse = klasse
};
context.Add(schueler);

context.SaveChanges();
*/