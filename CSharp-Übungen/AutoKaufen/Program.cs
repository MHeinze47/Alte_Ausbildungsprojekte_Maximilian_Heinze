using System;
using System.Collections.Generic;
using System.Linq;
using Autohersteller;

namespace AutoKaufen
{
    class Program
    {
        static Besitzer besitzer;
        static Auto     auto;

        static void Main(string[] args)
        {
            string eingabe;
            Console.WriteLine("Willkommen bei AutoKauf. Was möchten Sie tun?");

            do
            {
                eingabe = Console.ReadLine().ToLower();
                switch (eingabe)
                {
                    case "besitzer erstellen":
                        BesitzerErstellen();
                        break;

                    case "auto kaufen":
                        AutoKaufen();
                        break;

                    case "auto anmelden":
                        AutoAnmelden();
                        break;

                    case "auto fahren":
                        AutoFahren();
                        break;

                    case "hilfe":
                        Hilfe();
                        break;

                    case "mh47":
                        Abkürzungsfunktion();
                        break;

                    default:
                        Console.WriteLine("Mit dem Befehl \"hilfe\" wird eine Befehlsliste ausgegeben");
                        break;
                }

            } while (eingabe != "beenden");
        }

        static void BesitzerErstellen()
        {
            auto = null;

            Console.WriteLine("Geben Sie den Vornamen ein: ");
            string eingabe = Console.ReadLine();
            string vorname = Eingabepruefer(eingabe);
            if (vorname == null)
            {
                Console.WriteLine("Versuchen Sie es erneut.");
                return;
            }

            Console.WriteLine("Geben Sie den Nachnamen ein: ");
            eingabe = Console.ReadLine();
            string nachname = Eingabepruefer(eingabe);
            if (nachname == null)
            {
                Console.WriteLine("Versuchen Sie es erneut.");
                return;
            }

            Console.WriteLine("Geben Sie der/die Person ein Geburtsdatum. Geben Sie das Geburtsdatum wiefolgt ein: \"tt.MM.jjjj\".");
            string geburtsdatum = Console.ReadLine();

            besitzer = new Besitzer(vorname, nachname, geburtsdatum);
        }

        static void AutoKaufen()
        {
            if (besitzer == null)
            {
                Console.WriteLine("Legen Sie erst einen Besitzer an.");
                return;
            }

            AuflistungVerfügbarerAutos aufzählungAllerPkws = new AuflistungVerfügbarerAutos();
            string automarkenListe = string.Join(", ", aufzählungAllerPkws.RegestrierteAutos
                .Select(i => i.Marke.ToString())
                .Distinct());

            Console.WriteLine($"Welche Automarke möchten Sie kaufen? Verfügbar sind: {automarkenListe}"); 
            string eingabe = Console.ReadLine();
            Automarke? bestimmteMarke = EingabeEntsprichtAutomarke(eingabe);
            if (bestimmteMarke == null)
            {
                Console.WriteLine("Versuchen Sie es erneut.");
                return;
            }

            List<Automodell> automodelleEinerMarke = aufzählungAllerPkws.RegestrierteAutos
                .Where(i => i.Marke == bestimmteMarke)
                .Select(i => i.Modell)
                .ToList();
            string automodellListe = string.Join(", ", automodelleEinerMarke
                .Select(i => i.ToString()));
            
            Console.WriteLine($"Welches Automodell möchten Sie kaufen: {automodellListe}");
            eingabe = Console.ReadLine();
            Automodell? bestimmtesModell = EingabeEntsprichtAutomodell(eingabe, automodelleEinerMarke);
            if (bestimmtesModell == null)
            {
                Console.WriteLine("Versuchen Sie es erneut.");
                return;
            }

            auto = new Auto((Automarke)bestimmteMarke, (Automodell)bestimmtesModell); 
            if (auto.BestimmterNeuwagen == null)
            {
                return;
            }
            besitzer.BesitzerErhältAuto(auto);

            Console.WriteLine($"{besitzer.Vorname} {besitzer.Nachname} hat sich ein {auto.BestimmterNeuwagen.Marke} {auto.BestimmterNeuwagen.Modell} gekauft.");
        }

        static void AutoAnmelden()
        {
            if (besitzer == null)
            {
                Console.WriteLine("Legen Sie erst einen Besitzer an.");
                return;
            }

            if (besitzer.GekauftesAuto == null)
            {
                Console.WriteLine("Kaufen Sie sich erst ein Auto.");
                return;
            }

            Console.WriteLine("Geben Sie Ihr Auto ein Kennzeichen.");
            string kennzeichen = Console.ReadLine();

            auto.AutoBekommtKennzeichen(kennzeichen);
        }

        static void AutoFahren()
        {
            int? streckenAnzahl;
            string eingabe;
            bool wiederholen = false;

            if (besitzer == null)
            {
                Console.WriteLine("Legen Sie erst einen Besitzer an.");
                return;
            }

            if (besitzer.GekauftesAuto == null)
            {
                Console.WriteLine("Kaufen Sie sich erst ein Auto.");
                return;
            }

            if (auto.Kennzeichen == null) 
            {
                Console.WriteLine("Das Auto braucht ein Kennzeichen.");
                return;
            }

            Console.WriteLine("Wie viele Abschnitte wollen Sie fahren? Es gibt eine Mindestanzahl von 5: ");
            do
            {
                eingabe = Console.ReadLine();
                streckenAnzahl = IntZahlenpruefer(eingabe);

                if (streckenAnzahl == null)
                {
                    Console.WriteLine("Versuchen Sie es erneut.");
                }
                else if (streckenAnzahl >= 5)
                {
                    wiederholen = true;
                    Console.WriteLine($"Sie werden {streckenAnzahl} Abschnitte fahren!");
                }
                else
                {
                    Console.WriteLine("Sie müssen mindestens 5 Abschnitte fahren.");
                }

            } while (wiederholen == false);

            double kilometerstand = 0;
            double minutenstand = 0;

            for (int i = 0; i < streckenAnzahl; i++)
            {
                wiederholen = false;
                Console.WriteLine("Wollen Sie die \"Zeit\" der Teilstrecke oder die \"Länge\" der Strecke einberechnen?");
                do
                {
                    eingabe = Console.ReadLine().ToLower();
                    eingabe = Eingabepruefer(eingabe);
                    
                    switch (eingabe)
                    {
                        case "zeit":
                            wiederholen = true;
                            break;
                        case "länge":
                            wiederholen = true;
                            break;
                        default:
                            Console.WriteLine("Versuchen Sie es erneut.");                 
                            break;
                    }
                    
                } while (wiederholen == false);

                double?[] kilometerUndMinutenAngabe;
                switch (eingabe)
                {                 
                    case "zeit":                
                        do
                        {
                            kilometerUndMinutenAngabe = StreckenZeitBerechnen(i);
                            if (kilometerUndMinutenAngabe == null)
                            {
                                wiederholen = false;
                            }
                            else
                            {
                                wiederholen = true;
                            }

                        } while (wiederholen == false);

                        kilometerstand += (double)kilometerUndMinutenAngabe[0];
                        minutenstand   += (double)kilometerUndMinutenAngabe[1];
                        break;

                    case "länge":
                        do
                        {
                            kilometerUndMinutenAngabe = StreckenLängeBerechnen(i);
                            if (kilometerUndMinutenAngabe == null)
                            {
                                wiederholen = false;
                            }
                            else
                            {
                                wiederholen = true;
                            }

                        } while (wiederholen == false);

                        kilometerstand += (double)kilometerUndMinutenAngabe[0];
                        minutenstand   += (double)kilometerUndMinutenAngabe[1];
                        break;

                    default:
                        Console.WriteLine("Dieser Fehler sollte nicht möglich sein. Die Berechnung ist momentan fehlerhaft.");
                        break;
                }
            }

            Console.WriteLine($"\nDie aktuellen Fahrten lagen insgesamt bei {kilometerstand} Kilometer und {minutenstand} Minuten.");
        }

        static void Hilfe()
        {
            Console.WriteLine("Befehle: ");
            Console.WriteLine("auto fahren          ~ Das Auto fährt mindestens 5 Abschnitte, die angegeben werden müssen.");
            Console.WriteLine("auto anmelden        ~ Das Auto bekommt ein Kennzeichen und darf gefahren werden.");
            Console.WriteLine("auto kaufen          ~ Der Besitzer bekommt ein bestimmtes Auto.");
            Console.WriteLine("beenden              ~ Das Programm wird beendet.");
            Console.WriteLine("besitzer erstellen   ~ Es wird eine Person erstellt, welches ein Auto kaufen kann.");
            Console.WriteLine("hilfe                ~ Es wird eine Befehlsliste ausgegeben.");
        }

        static string Eingabepruefer(string eingabe)
        {
            bool beinhaltetInt = eingabe.Any(char.IsDigit);
            if (beinhaltetInt == true)
            {
                Console.WriteLine("Bitte geben Sie keine Zahl ein!");
                return null;
            }

            bool beinhaltetLeerzeichenOderNichts = string.IsNullOrWhiteSpace(eingabe);
            if (beinhaltetLeerzeichenOderNichts == true)
            {
                Console.WriteLine("Ihre Eingabe ist nicht akzeptabel.");
                return null;
            }
           
            return eingabe;
        }

        static int? IntZahlenpruefer(string eingabe)
        {
            int zahl;

            bool istZahl = int.TryParse(eingabe, out zahl);
            if (istZahl == false)
            {
                Console.WriteLine("Bitte geben Sie nur Zahlen ein.");
                return null;
            }

            return zahl;
        }

        static double? DoubleZahlenpruefer(string eingabe)
        {
            double zahl;

            bool istZahl = double.TryParse(eingabe, out zahl);
            if (istZahl == false)
            {
                Console.WriteLine("Bitte geben Sie nur Zahlen ein.");
                return null;
            }

            return zahl;
        }

        static Automarke? EingabeEntsprichtAutomarke(string eingabe)
        {
            Automarke bestimmteAutomarke;
            
            bool istMarke = Enum.TryParse(eingabe, out bestimmteAutomarke);
            if (istMarke == false)
            {
                Console.WriteLine("Diese Automarke gibt es nicht.");
                return null;
            }

            return bestimmteAutomarke;
        }

        static Automodell? EingabeEntsprichtAutomodell(string eingabe, List<Automodell> automodellEinerMarke)
        {
            try
            {
                Automodell bestimmtesAutomodell = automodellEinerMarke.Single(i => i.ToString() == eingabe);
                return bestimmtesAutomodell;
            }
            catch (Exception)
            {
                Console.WriteLine("Dieses Auto gibt es nicht.");
                return null;
            }
        }

        static double?[] StreckenLängeBerechnen(int streckenabschnitt) 
        {
            Console.WriteLine($"Wie viel Kilometer willst du im Streckenabschnitt {streckenabschnitt} fahren?");
            string eingabe = Console.ReadLine();
            double? kilometer = DoubleZahlenpruefer(eingabe);
            if (kilometer == null)
            {
                Console.WriteLine("Versuchen Sie es erneut.");
                return null;
            }
            else if (kilometer == 0)
            {
                Console.WriteLine("Die Zahl 0 ist in diesem Fall unzuverlässig.");
                return null;
            }

            kilometer = Math.Round((double)kilometer, 2);

            Console.WriteLine($"Wie viel KM/H fahren Sie im Streckenabschnitt {streckenabschnitt}?");
            eingabe = Console.ReadLine();
            double? kmProH = DoubleZahlenpruefer(eingabe);
            if (kmProH == null)
            {
                Console.WriteLine("Versuchen Sie es erneut.");
                return null;
            }
            else if (kmProH == 0)
            {
                Console.WriteLine("Die Zahl 0 ist in diesem Fall unzuverlässig.");
                return null;
            }

            kmProH = Math.Round((double)kmProH, 2);
            double? stunden = kilometer / kmProH;
            double? minuten = stunden * 60;
            minuten = Math.Round((double)minuten, 2);

            Console.WriteLine($"Im Streckenabschnitt {streckenabschnitt} sind Sie {kilometer} Kilometer und {minuten} Minuten gefahren.");
            double?[] kilometerUndMinutenAngaben = { kilometer, minuten };
            return kilometerUndMinutenAngaben;
        }
        
        static double?[] StreckenZeitBerechnen(int streckenabschnitt)
        {         
            Console.WriteLine($"Wie viele Minuten willst du im Streckenabschnitt {streckenabschnitt} fahren?");
            string eingabe = Console.ReadLine();
            double? minuten = DoubleZahlenpruefer(eingabe);   
            if (minuten == null)
            {
                Console.WriteLine("Versuchen Sie es erneut.");
                return null;
            }
            else if (minuten == 0)
            {
                Console.WriteLine("Die Zahl 0 ist in diesem Fall unzuverlässig.");
                return null;
            }

            minuten = Math.Round((double)minuten, 2);
            double? stunden = minuten / 60;

            Console.WriteLine($"Wie viel KM/H fahren Sie im Streckenabschnitt {streckenabschnitt}?");
            eingabe = Console.ReadLine();
            double? kmProH = DoubleZahlenpruefer(eingabe);
            if (kmProH == null)
            {
                Console.WriteLine("Versuchen Sie es erneut.");
                return null;
            }
            else if (kmProH == 0)
            {
                Console.WriteLine("Die Zahl 0 ist in diesem Fall unzuverlässig.");
                return null;
            }

            kmProH = Math.Round((double)kmProH, 2);
            double? kilometer = kmProH * stunden;
            kilometer = Math.Round((double)kilometer, 2);

            Console.WriteLine($"Im Streckenabschnitt {streckenabschnitt} sind Sie {kilometer} Kilometer und {minuten} Minuten gefahren.");
            double?[] kilometerUndMinutenAngaben = { kilometer, minuten };
            return kilometerUndMinutenAngaben; 
        }

        static void Abkürzungsfunktion()
        {
            besitzer = null;
            auto = null;
            besitzer = new Besitzer("Maximilian", "Heinze", "04.07.2001");
            auto = new Auto(Automarke.Audi, Automodell.A3);
            auto.AutoBekommtKennzeichen("OE MH 47");
            Console.WriteLine("Die Abkürzungsfunktion ist erfolgreich gelungen.");
        }
    }
}
