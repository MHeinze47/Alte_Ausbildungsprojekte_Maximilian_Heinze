using System;
using System.IO;

namespace ZitateSpeichern
{
    class zitateSpeichern
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Willkommen: Dieses Programm kann Zitate von berühmten Menschen ausgeben. Es können auch eigene gespeichert, gelöscht und ausgegeben werden.");
            Console.WriteLine("Für eigene Zitate müssen Sie \"speichern\", \"löschen\" oder \"ausgeben\" eingeben.");
            string wiederholung;
            do
            {
                string eingabe = Eingabe();
                if (eingabe == null)
                {
                    Console.WriteLine("Es gab ein Fehler!");
                    Console.ReadKey();
                    return;
                }
                Ausgabe(eingabe);
                Console.WriteLine("\nWollen Sie einen weiteren Zitat lesen? ja / nein: ");
                wiederholung = Console.ReadLine().ToLower();
            } while (wiederholung == "ja");
        }

        private static string Eingabe()
        {
            Console.WriteLine("Welches Zitat von welcher Person möchten Sie lesen? ");
            Console.Write("Stephen Hawking, Albert Einstein, Konfuzius, Walt Disney, Estée Lauder, Franz Kafka, Victor Hugo, Steve Jobs, \nEmil Baschnonga, Aristoteles, Booker T. Washington, Thomas Alva Edison, Leonardo da Vinci oder Audrey Hepburn\n\nBitte geben Sie den kompletten Namen ein: ");
            string eingabe = Console.ReadLine();
            int zahl;

            if (string.IsNullOrEmpty(eingabe))
            {
                Console.WriteLine("Bitte geben sie was ein.");
                return null;
            }

            bool istZahl = int.TryParse(eingabe, out zahl);

            if (istZahl)
            {
                Console.WriteLine("Geben sie bitte keine Zahl ein.");
                return null;
            }

            return eingabe;
        }

        private static string Ausgabe(string eingabe)
        {
            string stephenHawking = "Stephen Hawking\t\t~ \"Intelligenz ist die Fähigkeit, sich dem Wandel anzupassen.\"";
            string albertEinstein = "Albert Einstein\t\t~ \"Phantasie ist wichtiger als Wissen, denn Wissen ist begrenzt.\"";
            string konfuzius = "Konfuzius\t\t~ \"Es ist nicht von Bedeutung, wie langsam du gehst, solange du nicht stehenbleibst.\"";
            string waltDisney = "Walt Disney\t\t~ \"Alle Träume können wahr werden, wenn wir den Mut haben, ihnen zu folgen.\"";
            string esteeLauder = "Estée Lauder\t\t~ \"Ich habe niemals an Erfolg geglaubt. Ich habe dafür gearbeitet.\"";
            string franzKafka = "Franz Kafka\t\t~ \"Wege entstehen dadurch, dass man sie geht.\"";
            string victorHugo = "Victor Hugo\t\t~ \"Nichts auf der Welt ist so mächtig wie eine Idee, deren Zeit gekommen ist.\"";
            string steveJobs = "Steve Jobs\t\t~ \"Menschen, die verrückt genug sind zu denken, sie könnten die Welt verändern, sind diejenigen, \ndie es auch tun.\"";
            string emilBaschnonga = "Emil Baschnonga\t\t~ \"Auf dem Weg zum Erfolg herrscht viel Stoß-und Gegenverkehr.\"";
            string aristoteles = "Aristoteles\t\t~ \"Wir sind das, was wir wiederholt tun. Vorzüglichkeit ist daher keien Handlung, sondern eine \nGewohnheit.\"";
            string bookerTWashington = "Booker T. Washington\t\t~ \"Der Erfolg ist nicht danach zu beurteilen, was ein Mensch im Leben erreicht, sondern nach den \nHindernissen, die er auf dem Weg zum Erfolg überwunden hat.\"";
            string thomasAlvaEdison = "Thomas Alva Edison\t\t~ \"Unsere größte Schwäche liegt im Aufgeben. Der sichere Weg zum Erfolg ist immer, es doch noch \neinemal zu versuchen.\"";
            string leonardoDaVinci = "Leonardo da Vinci\t\t~ \"Hindernisse können mich nicht aufhalten; Entschlossenheit bringt jedes Hindernis zu Fall.\"";
            string audreyHepburn = "Audrey Hepburn\t\t~ \"Das wichtigste ist, dein Leben zu genießen -Glücklich zu sein -Das ist alles, was zählt.\"";

            string[] anzahl = { stephenHawking, albertEinstein, konfuzius, waltDisney, esteeLauder, franzKafka, victorHugo, steveJobs, emilBaschnonga, aristoteles, bookerTWashington, thomasAlvaEdison, leonardoDaVinci, audreyHepburn };

            switch (eingabe)
            {
                case "Stephen Hawking":
                    Console.WriteLine(anzahl[0]);
                    break;
                case "Albert Einstein":
                    Console.WriteLine(anzahl[1]);
                    break;
                case "Konfuzius":
                    Console.WriteLine(anzahl[2]);
                    break;
                case "Walt Disney":
                    Console.WriteLine(anzahl[3]);
                    break;
                case "Esteé Lauder":
                    Console.WriteLine(anzahl[4]);
                    break;
                case "Franz Kafka":
                    Console.WriteLine(anzahl[5]);
                    break;
                case "Victor Hugo":
                    Console.WriteLine(anzahl[6]);
                    break;
                case "Steve Jobs":
                    Console.WriteLine(anzahl[7]);
                    break;
                case "Emil Baschnonga":
                    Console.WriteLine(anzahl[8]);
                    break;
                case "Aristoteles":
                    Console.WriteLine(anzahl[9]);
                    break;
                case "Booker T. Washington":
                    Console.WriteLine(anzahl[10]);
                    break;
                case "Thomas Alva Edison":
                    Console.WriteLine(anzahl[11]);
                    break;
                case "Leonardo da Vinci":
                    Console.WriteLine(anzahl[12]);
                    break;
                case "Audrey Hepburn":
                    Console.WriteLine(anzahl[13]);
                    break;
                case "speichern":
                    ZitatSpeichern();
                    break;
                case "löschen":
                    ZitatLöschen();
                    break;
                case "ausgeben":
                    ZitatAusgeben();
                    break;
                default:
                    Console.WriteLine("Überprüfen Sie ihre Eingabe.");
                    break;
            }

            return eingabe;
        }

        static void ZitatSpeichern()
        {
            string filename = @"G:\Maximilian\C#\CSharp-Übungen\ZitateSpeichern\obj\EinzelnerZitat.txt";
            if (File.Exists(filename))
            {
                Console.WriteLine("Sie haben schon ein Zitat geschrieben. Bitte löschen Sie dieses Zitat.");
            }
            else
            {
                Console.WriteLine("Was wollen Sie für Ihr Zitat schreiben?");
                string zitateingabe = Console.ReadLine();
                if (string.IsNullOrEmpty(zitateingabe))
                {
                    Console.WriteLine("Bitte geben Sie was ein.");
                    return;
                }

                Console.WriteLine("Wie ist Ihr Vorname und Nachname?");
                string name = Console.ReadLine();
                if (string.IsNullOrEmpty(name))
                {
                    Console.WriteLine("Bitte geben Sie ihr Namen ein.");
                    return;
                }

                File.WriteAllLines(filename, new[] { zitateingabe, name });
                Console.WriteLine("Gespeichert!");
            }  
        }
        static void ZitatLöschen()
        {
            string filename = @"G:\Maximilian\C#\CSharp-Übungen\ZitateSpeichern\obj\EinzelnerZitat.txt";
            if (File.Exists(filename))
            {
                Console.WriteLine("Sind Sie sicher Ihr Zitat zu löschen? y / n");
                string eingabe = Console.ReadLine().ToLower();
                if (eingabe != "y")
                {
                    Console.WriteLine("Der Löschvorgang wurde abgebrochen.");
                    return;
                }

                File.Delete(filename);
                Console.WriteLine("Ihr Zitat wurde gelöscht.");
            }
            else
            {
                Console.WriteLine("Sie haben kein Zitat gespeichert.");
            }
        }

        static void ZitatAusgeben()
        {
            string filename = @"G:\Maximilian\C#\CSharp-Übungen\ZitateSpeichern\obj\EinzelnerZitat.txt";
            if (File.Exists(filename))
            {
                string[] gespeicherterZitat = File.ReadAllLines(filename);
                string zitat = gespeicherterZitat[0];
                string name = gespeicherterZitat[1];

                Console.WriteLine($"{name}\t\t~ \"{zitat}\"");
            }
            else
            {
                Console.WriteLine("Sie haben kein Zitat gespeichert.");
            }
        }
    }
}
