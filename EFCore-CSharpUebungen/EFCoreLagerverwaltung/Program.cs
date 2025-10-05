using EFCoreLagerverwaltung.Data;
using EFCoreLagerverwaltung.Models;

internal class Program
{
    private static void Main(string[] args)
    {
        string eingabe;
        Console.WriteLine("Willkommen in der Lagerverwaltung. Was möchten Sie tun?\n");
        using EFCoreLagerverwaltungContext context = new EFCoreLagerverwaltungContext();

        do
        {
            eingabe = Console.ReadLine().ToLower();
            switch (eingabe)
            {
                case "erstellen":
                    Erstellen(context);
                    break;

                case "löschen":
                    Löschen(context);
                    break;

                case "ändern":
                    Ändern(context);
                    break;

                case "anzeigen":
                    Anzeigen(context);
                    break;

                case "auflisten":
                    Auflisten(context);
                    break;

                case "hilfe":
                    Hilfe();
                    break;

                case "beenden":
                    break;

                default:
                    Console.WriteLine("Mithilfe von \"hilfe\" wird eine Befehlsliste angezeigt.");
                    break;
            }

        } while (eingabe != "beenden");

        static void Erstellen(EFCoreLagerverwaltungContext context)
        {
            try
            {
                if (context.Kisten.Count() >= 50)
                {
                    Console.WriteLine("Das maximal Limit von 50 Kisten wurde erreicht.");
                    Console.WriteLine("\"Ändere\" oder \"löschen\" Sie eine Kiste.\n**Sie sind wieder im Hauptmenü**");
                    return;
                }

                Console.WriteLine("Wie breit ist die Kiste in cm?");
                string eingabe = Console.ReadLine();
                decimal? breite = Zahlenpruefer(eingabe);
                if (breite == null)
                {
                    Console.WriteLine("Versuchen Sie es erneut!\n**Sie sind wieder im Hauptmenü**");
                    return;
                }

                Console.WriteLine("Wie lang ist die Kiste in cm?");
                eingabe = Console.ReadLine();
                decimal? laenge = Zahlenpruefer(eingabe);
                if (laenge == null)
                {
                    Console.WriteLine("Versuchen Sie es erneut!\n**Sie sind wieder im Hauptmenü**");
                    return;
                }

                Console.WriteLine("Wie hoch ist die Kiste in cm?");
                eingabe = Console.ReadLine();
                decimal? hoehe = Zahlenpruefer(eingabe);
                if (hoehe == null)
                {
                    Console.WriteLine("Versuchen Sie es erneut!\n**Sie sind wieder im Hauptmenü**");
                    return;
                }

                context.Add(new Kiste((decimal)breite, (decimal)laenge, (decimal)hoehe));
                context.SaveChanges();
                Console.WriteLine($"Ihre erstellte Kiste wird die folgende ID bekommen: {context.Kisten.OrderBy(k => k.Id).Last().Id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(new string('-', 50));
                Console.WriteLine(ex);
                Console.WriteLine(new string('-', 50));
            }
        }

        static void Löschen(EFCoreLagerverwaltungContext context)
        {
            try
            {
                Console.WriteLine("Welche Kiste wollen Sie löschen? Geben Sie die gewünschte ID der Kiste ein: ");
                string eingabe = Console.ReadLine();
                decimal? zahl = Zahlenpruefer(eingabe);
                if (zahl == null)
                {
                    Console.WriteLine("Versuchen Sie es erneut!\n**Sie sind wieder im Hauptmenü**");
                    return;
                }

                int? gewünschteID = Convert.ToInt32(zahl);
                var bestimmteKiste = context.Kisten.Find(gewünschteID);
                if (bestimmteKiste == null)
                {
                    Console.WriteLine("Die eingegebene ID ist keiner Kiste zugeordnet!\nVersuchen Sie es erneut.\n**Sie sind wieder im Hauptmenü**");
                    return;
                }
                else
                {
                    Console.WriteLine($"Sicher, dass Sie die Kiste {gewünschteID} löschen wollen? ja / nein: ");
                }

                eingabe = Console.ReadLine().ToLower();
                if (eingabe != "ja")
                {
                    Console.WriteLine("Die Löschfunktion wurde abgebrochen.\n**Sie sind wieder im Hauptmenü**");
                    return;
                }

                context.Remove(bestimmteKiste);
                context.SaveChanges();
                Console.WriteLine($"Kiste {gewünschteID} wurde gelöscht.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(new string('-', 50));
                Console.WriteLine(ex);
                Console.WriteLine(new string('-', 50));
            }
        }

        static void Ändern(EFCoreLagerverwaltungContext context)
        {
            try
            {
                Console.WriteLine("Welche Kiste wollen Sie ändern? Geben Sie die gewünschte ID der Kiste ein: ");
                string eingabe = Console.ReadLine();
                decimal? zahl = Zahlenpruefer(eingabe);
                if (zahl == null)
                {
                    Console.WriteLine("Versuchen Sie es erneut!\n**Sie sind wieder im Hauptmenü**");
                    return;
                }

                int? gewünschteID = Convert.ToInt32(zahl);
                var bestimmteKiste = context.Kisten.Find(gewünschteID);
                if (bestimmteKiste == null)
                {
                    Console.WriteLine("Die eingegebene ID ist keiner Kiste zugeordnet!\nVersuchen Sie es erneut.\n**Sie sind wieder im Hauptmenü**");
                    return;
                }

                Console.WriteLine("Wie breit ist die Kiste in cm?");
                eingabe = Console.ReadLine();
                decimal? breite = Zahlenpruefer(eingabe);
                if (breite == null)
                {
                    Console.WriteLine("Versuchen Sie es erneut!\n**Sie sind wieder im Hauptmenü**");
                    return;
                }

                Console.WriteLine("Wie lang ist die Kiste in cm?");
                eingabe = Console.ReadLine();
                decimal? laenge = Zahlenpruefer(eingabe);
                if (laenge == null)
                {
                    Console.WriteLine("Versuchen Sie es erneut!\n**Sie sind wieder im Hauptmenü**");
                    return;
                }

                Console.WriteLine("Wie hoch ist die Kiste in cm?");
                eingabe = Console.ReadLine();
                decimal? hoehe = Zahlenpruefer(eingabe);
                if (hoehe == null)
                {
                    Console.WriteLine("Versuchen Sie es erneut!\n**Sie sind wieder im Hauptmenü**");
                    return;
                }

                bestimmteKiste.MasseAendern((decimal)breite, (decimal)laenge, (decimal)hoehe);
                context.SaveChanges();
                Console.WriteLine($"Die Daten der Kiste {gewünschteID} wurden geändert.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(new string('-', 50));
                Console.WriteLine(ex);
                Console.WriteLine(new string('-', 50));
            }
        }

        static void Anzeigen(EFCoreLagerverwaltungContext context)
        {
            try
            {
                Console.WriteLine("Aus welcher Kiste wollen Sie die Details sehen? Geben Sie die gewünschte ID der Kiste ein: ");
                string eingabe = Console.ReadLine();
                decimal? zahl = Zahlenpruefer(eingabe);
                if (zahl == null)
                {
                    Console.WriteLine("Versuchen Sie es erneut!\n**Sie sind wieder im Hauptmenü**");
                    return;
                }

                int? gewünschteID = Convert.ToInt32(zahl);
                var festgelegteKiste = context.Kisten.Find(gewünschteID);
                if (festgelegteKiste == null)
                {
                    Console.WriteLine("Die eingegebene ID ist keiner Kiste zugeordnet!\nVersuchen Sie es erneut.\n**Sie sind wieder im Hauptmenü**");
                    return;
                }
                else
                {
                    Console.WriteLine(festgelegteKiste);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(new string('-', 50));
                Console.WriteLine(ex);
                Console.WriteLine(new string('-', 50));
            }
        }

        static void Auflisten(EFCoreLagerverwaltungContext context)
        {
            try
            {
                Console.WriteLine($"Die Anzahl der verfügbaren Kisten:\t{context.Kisten.Count()}\n");

                for (int i = 1; i <= context.Kisten.OrderBy(k => k.Id).Last().Id; i++)
                {
                    var festgelegteKiste = context.Kisten.Find(i);

                    if (context.Kisten.Contains(festgelegteKiste))
                    {
                        Console.WriteLine(festgelegteKiste);
                    }
                    else if (!context.Kisten.Any())
                    {
                        Console.WriteLine("Es sind keine Kisten in der Lagerverwaltung vorhanden.\n**Sie sind wieder im Hauptmenü**");
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(new string('-', 50));
                Console.WriteLine(ex);
                Console.WriteLine(new string('-', 50));
            }
        }

        static void Hilfe()
        {
            Console.WriteLine("Befehle:\nÄndern\t\t~ Die Maße einer vorhandene Kiste kann geändert werden.");
            Console.WriteLine("Anzeigen\t~ Alle aktuellen Daten einer vorhandenen Kiste werden angezeigt.");
            Console.WriteLine("Auflisten\t~ Alle Daten von vorhandenen Kisten werden aufgelistet.");
            Console.WriteLine("Beenden\t\t~ Das Programm wird beendet.");
            Console.WriteLine("Erstellen\t~ Eine neue Kiste wird erstellt.");
            Console.WriteLine("Hilfe\t\t~ Alle Befehle werden aufgelistet.");
            Console.WriteLine("Löschen\t\t~ Eine vorhandene Kiste kann gelöscht werden.\n\t\t  Die Wiederherstellung einer gelöschten Kiste ist nicht möglich!");
            Console.WriteLine("\nInfo: \"Jede Funktion brechen Sie mit Falscheingaben ab. Nach einer Falscheingabe kommen Sie wieder zurück in das Menü. \nDie Funktion muss mit ein Befehl erneut aufgerufen werden. \nAußerdem werden alle Maßeinheiten in Centimeter angegeben. Aufgerundet wird an der 2 Stelle nach dem Komma.\"");
        }

        static decimal? Zahlenpruefer(string eingabe)
        {
            bool istZahl = decimal.TryParse(eingabe, out decimal zahl);

            if (!istZahl)
            {
                Console.WriteLine("Geben Sie bitte nur Zahlen ein, die weniger als 10 Ziffern besitzen!");
                return null;
            }

            if (zahl <= 0)
            {
                Console.WriteLine("Die Zahl 0 oder Negativzahlen sind in diesem Fall nicht brauchbar.");
                return null;
            }

            return zahl;
        }
    }
}