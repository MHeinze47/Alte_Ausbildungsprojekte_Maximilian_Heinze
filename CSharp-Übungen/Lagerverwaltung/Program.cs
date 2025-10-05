using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;

namespace Lagerverwaltung
{
    public class Program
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

        public static void Erstellen(List<Kiste> kistenverwaltung)
        {
            if (kistenverwaltung.Count >= 50)
            {
                Console.WriteLine("Das maximal Limit von 50 Kisten wurde erreicht.");
                Console.WriteLine("\"Ändere\" oder \"löschen\" Sie eine Kiste.\n**Sie sind wieder im Hauptmenü**");
                return;
            }

            Console.WriteLine("Wie breit ist die Kiste in cm?");
            string eingabe = Console.ReadLine();
            double? breite = Zahlenpruefer(eingabe);
            if (breite == null)
            {
                Console.WriteLine("Versuchen Sie es erneut!\n**Sie sind wieder im Hauptmenü**");
                return;
            }

            Console.WriteLine("Wie lang ist die Kiste in cm?");
            eingabe = Console.ReadLine();
            double? laenge = Zahlenpruefer(eingabe);
            if (laenge == null)
            {
                Console.WriteLine("Versuchen Sie es erneut!\n**Sie sind wieder im Hauptmenü**");
                return;
            }

            Console.WriteLine("Wie hoch ist die Kiste in cm?");
            eingabe = Console.ReadLine();
            double? hoehe = Zahlenpruefer(eingabe);
            if (hoehe == null)
            {
                Console.WriteLine("Versuchen Sie es erneut!\n**Sie sind wieder im Hauptmenü**");
                return;
            }

            for (byte i = 1; i <= 50; i++)
            {
                if (!kistenverwaltung.Any(kiste => kiste.ID == i))
                {
                    Console.WriteLine($"Ihre erstellte Kiste wird die folgende ID bekommen: {i}");
                    byte id = i;
                    kistenverwaltung.Add(new Kiste(id, (double)breite, (double)laenge, (double)hoehe));
                    break;
                }
            }
        }

        public static void Löschen(List<Kiste> kistenverwaltung)
        {
            Console.WriteLine("Welche Kiste wollen Sie löschen? Geben Sie die gewünschte ID der Kiste ein: ");
            string eingabe = Console.ReadLine();
            double? zahl = Zahlenpruefer(eingabe);
            byte? gewünschteID = Convert.ToByte(zahl);

            Kiste bestimmteKiste = kistenverwaltung.Find(kiste => kiste.ID == IDpruefer(gewünschteID));
            if (bestimmteKiste == null)                        // Prüft, ob die ID einer vorhandenen Kiste zugeordnet ist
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

            kistenverwaltung.Remove(bestimmteKiste);
            Console.WriteLine($"Kiste {gewünschteID} wurde gelöscht.");
        }

        public static void Ändern(List<Kiste> kistenverwaltung)
        {
            Console.WriteLine("Welche Kiste wollen Sie ändern? Geben Sie die gewünschte ID der Kiste ein: ");
            string eingabe = Console.ReadLine();
            double? zahl = Zahlenpruefer(eingabe);
            byte? gewünschteID = Convert.ToByte(zahl);

            var bestimmteKiste = kistenverwaltung.Find(kiste => kiste.ID == IDpruefer(gewünschteID));
            if (bestimmteKiste == null)
            {
                Console.WriteLine("Die eingegebene ID ist keiner Kiste zugeordnet!\nVersuchen Sie es erneut.\n**Sie sind wieder im Hauptmenü**");
                return;
            }

            Console.WriteLine("Wie breit ist die Kiste in cm?");
            eingabe = Console.ReadLine();
            double? breite = Zahlenpruefer(eingabe);
            if (breite == null)
            {
                Console.WriteLine("Versuchen Sie es erneut!\n**Sie sind wieder im Hauptmenü**");
                return;
            }

            Console.WriteLine("Wie lang ist die Kiste in cm?");
            eingabe = Console.ReadLine();
            double? laenge = Zahlenpruefer(eingabe);
            if (laenge == null)
            {
                Console.WriteLine("Versuchen Sie es erneut!\n**Sie sind wieder im Hauptmenü**");
                return;
            }

            Console.WriteLine("Wie hoch ist die Kiste in cm?");
            eingabe = Console.ReadLine();
            double? hoehe = Zahlenpruefer(eingabe);
            if (hoehe == null)
            {
                Console.WriteLine("Versuchen Sie es erneut!\n**Sie sind wieder im Hauptmenü**");
                return;
            }

            bestimmteKiste.MasseAendern((double)breite, (double)laenge, (double)hoehe);

            Console.WriteLine($"Die Daten der Kiste {gewünschteID} wurden geändert.");
        }

        public static void Anzeigen(List<Kiste> kistenverwaltung)
        {
            Console.WriteLine("Aus welcher Kiste wollen Sie die Details sehen? Geben Sie die gewünschte ID der Kiste ein: ");
            string eingabe = Console.ReadLine();
            double? zahl = Zahlenpruefer(eingabe);
            byte? gewünschteID = Convert.ToByte(zahl);
            var festgelegteKiste = kistenverwaltung.Find(kiste => kiste.ID == IDpruefer(gewünschteID));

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

        public static void Auflisten(List<Kiste> kistenverwaltung)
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
                    Console.WriteLine("Es sind keine Kisten in der Lagerverwaltung vorhanden.\n**Sie sind wieder im Hauptmenü**");
                    break;
                }
            }
        }

        public static void Hilfe()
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

        public static double? Zahlenpruefer(string eingabe)
        {
            bool istZahl = double.TryParse(eingabe, out double zahl);

            if (!istZahl)
            {
                Console.WriteLine("Geben Sie bitte nur Gleitzahlen ein!");
                return null;
            }

            if (zahl <= 0)
            {
                Console.WriteLine("Die Zahl 0 oder Negativzahlen sind in diesem Fall unzuverlässig.");
                return null;
            }

            return zahl;
        }

        public static byte? IDpruefer(byte? gewünschteID)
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
    }
}