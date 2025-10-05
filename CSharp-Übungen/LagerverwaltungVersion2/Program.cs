using System;
using System.Collections.Generic;
using System.Linq;

namespace LagerverwaltungVersion2
{
    class Program
    {
        static void Main(string[] args)
        {
            string eingabe;
            Console.WriteLine("Willkommen in der Lagerverwaltung. Was möchten Sie tun?\n");
            List<Kiste> kistenverwaltung = new List<Kiste>();

            do
            {
                eingabe = Console.ReadLine().ToLower();
                switch (eingabe)
                {
                    case "erstellen":
                        Erstellen(kistenverwaltung);
                        break;

                    case "löschen":
                        Löschen(kistenverwaltung);
                        break;

                    case "ändern":
                        Ändern(kistenverwaltung);
                        break;

                    case "anzeigen":
                        Anzeigen(kistenverwaltung);
                        break;

                    case "auflisten":
                        Auflisten(kistenverwaltung);
                        break;

                    case "hilfe":
                        Hilfe();
                        break;
                    

                    default:
                        Console.WriteLine("Mithilfe von \"hilfe\" wird eine Befehlsliste angezeigt.");
                        break;
                }

            } while (eingabe != "beenden");
        }

        static void Erstellen(List<Kiste> kistenverwaltung)
        {
            try
            {
                
                if (kistenverwaltung.Count > 50)
                {
                    Console.WriteLine("Das maximal Limit von 50 Kisten wurde erreicht.");
                    Console.WriteLine("\"Ändere\" oder \"löschen\" Sie eine Kiste.");
                    return;
                }

                Console.WriteLine("Wie breit ist die Kiste in mm?");
                string eingabe = Console.ReadLine();
                uint? breite = Zahlenpruefer(eingabe);
                if (breite == null)
                {
                    Console.WriteLine("Versuchen Sie es erneut!");
                    return;
                }

                Console.WriteLine("Wie lang ist die Kiste in mm?");
                eingabe = Console.ReadLine();
                uint? laenge = Zahlenpruefer(eingabe);
                if (laenge == null)
                {
                    Console.WriteLine("Versuchen Sie es erneut!");
                    return;
                }

                Console.WriteLine("Wie hoch ist die Kiste in mm?");
                eingabe = Console.ReadLine();
                uint? hoehe = Zahlenpruefer(eingabe);
                if (hoehe == null)
                {
                    Console.WriteLine("Versuchen Sie es erneut!");
                    return;
                }
                uint? ergebnis = breite / laenge; 
                for (uint i = 1; i <= 50; i++)
                {
                    if (!kistenverwaltung.Any(kiste => kiste.ID == i))
                    {
                        Console.WriteLine($"Ihre erstellte Kiste wird die folgende ID bekommen: {i}");
                        uint id = i;
                        kistenverwaltung.Add(new Kiste(id, breite, laenge, hoehe));
                        break;
                    }
                }
            }
            catch(Exception e)
            {
                Console.WriteLine($"Error: {e}");
            }
        }

        static void Löschen(List<Kiste> kistenverwaltung)
        {
            try
            {
                Console.WriteLine("Welche Kiste wollen Sie löschen? Geben Sie die gewünschte ID der Kiste ein: ");
                string eingabe = Console.ReadLine();
                uint? gewünschteID = Zahlenpruefer(eingabe);

                Kiste bestimmteKiste = kistenverwaltung.Find(kiste => kiste.ID == IDpruefer(gewünschteID));
                if (bestimmteKiste == null)                        // Prüft, ob die ID einer vorhandenen Kiste zugeordnet ist
                {
                    Console.WriteLine("Die eingegebene ID ist keiner Kiste zugeordnet!\nVersuchen Sie es erneut.");
                    return;
                }
                else
                {
                    Console.WriteLine($"Sicher das Sie die Kiste {gewünschteID} löschen wollen? y / n: ");
                }

                eingabe = Console.ReadLine().ToLower();
                if (eingabe != "y")
                {
                    Console.WriteLine("Die Löschfunktion wurde abgebrochen.");
                    return;
                }

                kistenverwaltung.Remove(bestimmteKiste);
                Console.WriteLine($"Kiste {gewünschteID} wurde gelöscht.");
            }
            catch(Exception e)
            {
                Console.WriteLine($"Error: {e.StackTrace}");
            }
        }

        static void Ändern(List<Kiste> kistenverwaltung)
        {
            try
            {
                Console.WriteLine("Welche Kiste wollen Sie ändern? Geben Sie die gewünschte ID der Kiste ein: ");
                string eingabe = Console.ReadLine();
                uint? gewünschteID = Zahlenpruefer(eingabe);

                var bestimmteKiste = kistenverwaltung.Find(kiste => kiste.ID == IDpruefer(gewünschteID));
                if (bestimmteKiste == null)
                {
                    Console.WriteLine("Die eingegebene ID ist keiner Kiste zugeordnet!\nVersuchen Sie es erneut.");
                    return;
                }

                Console.WriteLine("Wie breit ist die Kiste in mm?");
                eingabe = Console.ReadLine();
                uint? breite = Zahlenpruefer(eingabe);
                if (breite == null)
                {
                    Console.WriteLine("Versuchen Sie es erneut!");
                    return;
                }

                Console.WriteLine("Wie lang ist die Kiste in mm?");
                eingabe = Console.ReadLine();
                uint? laenge = Zahlenpruefer(eingabe);
                if (laenge == null)
                {
                    Console.WriteLine("Versuchen Sie es erneut!");
                    return;
                }

                Console.WriteLine("Wie hoch ist die Kiste in mm?");
                eingabe = Console.ReadLine();
                uint? hoehe = Zahlenpruefer(eingabe);
                if (hoehe == null)
                {
                    Console.WriteLine("Versuchen Sie es erneut!");
                    return;
                }

                bestimmteKiste.MasseAendern(breite, laenge, hoehe);

                Console.WriteLine($"Die Daten in Kiste {gewünschteID} wurde geändert.");
            }
            catch(Exception e)
            {
                Console.WriteLine($"Error: {e.StackTrace}");
            }
        }

        static void Anzeigen(List<Kiste> kistenverwaltung)
        {
            try
            {
                Console.WriteLine("Aus welcher Kiste wollen Sie die Details sehen? Geben Sie die gewünschte ID der Kiste ein: ");
                string eingabe = Console.ReadLine();
                uint? gewünschteID = Zahlenpruefer(eingabe);
                var festgelegteKiste = kistenverwaltung.Find(kiste => kiste.ID == IDpruefer(gewünschteID));

                if (festgelegteKiste == null)
                {
                    Console.WriteLine("Die eingegebene ID ist keiner Kiste zugeordnet!\nVersuchen Sie es erneut.");
                    return;
                }
                else
                {
                    Console.WriteLine(festgelegteKiste);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error: {e.StackTrace}");
            }
        }

        static void Auflisten(List<Kiste> kistenverwaltung)
        {
            try
            {
                Console.WriteLine($"Die Anzahl der verfügbaren Kisten:\t{kistenverwaltung.Count}\n");

                for (uint i = 1; i <= 50; i++)
                {
                    var festgelegteKiste = kistenverwaltung.Find(kiste => kiste.ID == i);

                    if (kistenverwaltung.Contains(festgelegteKiste))
                    {
                        Console.WriteLine(festgelegteKiste);
                    }
                    else if (kistenverwaltung.Count == 0)
                    {
                        Console.WriteLine("Es sind keine Kisten in der Lagerverwaltung vorhanden.");
                        break;
                    }
                }
            }
            catch(Exception e)
            {
                Console.WriteLine($"Error: {e.StackTrace}");
            }
        }

        static void Hilfe()
        {
            Console.WriteLine("Befehle:\nÄndern\t\t~ Die Daten einer vorhandene Kiste kann geändert werden.");
            Console.WriteLine("Anzeigen\t~ Alle aktuellen Daten einer vorhandenen Kiste wird angezeigt.");
            Console.WriteLine("Auflisten\t~ Alle ID's der vorhandenen Kisten werden aufgelistet.");
            Console.WriteLine("Beenden\t\t~ Das Programm wird beendet.");
            Console.WriteLine("Erstellen\t~ Eine Kiste wird erstellt.");
            Console.WriteLine("Hilfe\t\t~ Alle Befehle werden aufgelistet.");
            Console.WriteLine("Löschen\t\t~ Eine vorhandene Kiste kann gelöscht werden.");
        }

        static uint? Zahlenpruefer(string eingabe)
        {
            try
            {
                uint zahl;
                bool istZahl = uint.TryParse(eingabe, out zahl);

                if (!istZahl)
                {
                    Console.WriteLine("Geben Sie bitte nur Nummern ein!");
                    return null;
                }
                /*
                if (zahl == 0)
                {
                    Console.WriteLine("Die Zahl 0 ist in diesem Fall unzuverlässig.");
                    return null;
                }*/

                return zahl;
            }
            catch(Exception e)
            {
                Console.WriteLine($"Error: {e.StackTrace}");
                return null;
            }
        }

        static uint? IDpruefer(uint? gewünschteID)
        {
            try
            {
                if (gewünschteID == null)
                {
                    Console.WriteLine("Versuchen Sie es erneut!");
                    return null;
                }

                else if (gewünschteID > 50)
                {
                    Console.WriteLine("Diese ID ist über dem Lagerverwaltungslimit.\nVersuchen Sie es erneut!");
                    return null;
                }

                return gewünschteID;
            }
            catch(Exception e)
            {
                Console.WriteLine($"Error: {e.StackTrace}");
                return null;
            }
        }
        /*
        static File Filepruefer()
        {
            string dateipfad = @"G:\Maximilian\C#\CSharp-Übungen\LagerverwaltungVersion2\exceptionRegister.txt";
        }*/
    }
}
                
