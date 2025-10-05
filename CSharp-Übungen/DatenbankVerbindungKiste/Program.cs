/* Crud operation; Aktuelle SQLite Version: 3.41.2; https://zetcode.com/csharp/sqlite/
 * 
 * AUFGABE: 1. Erstelle eine DB mit mehreren Kisten drinne.                                                             *FERTIG*
 *          2. Die Tabelle Kiste soll aus einer Datenbank-Datei ausgelesen (laden) werden.                              *FERTIG*
            3. Eine Kiste soll in der DB Tabelle hinzugefügt werden können.                                             *FERTIG*
            4. Erstelle eine Berechnung in der Klasse Kiste, die das Volumen der Kiste errechnen kann.                  *FERTIG*
            5. Versuch nicht nur die Datensätze in der DB auszulesen, sondern lösche, bearbeite & erstellen diese auch. *FERTIG*

Unwichtiger Code zum ausprobieren:      var foo = sqlite_conn.State.ToString();
                                        string filepath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData).ToString(); --> \\clicsdc02\Ordnerumleitungen\max\AppData\Roaming
                                        Environment.CurrentDirectory --> Pfad zum debuggten Programm
                                        reader.RecordsAffected; // The number of rows inserted, updated or deleted. -1 for SELECT statements.
                                        SQLite Anweisung um alle Tabellennamen aus einer DB anzuzeigen: SELECT name FROM sqlite_master WHERE type = 'table';
 */
using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace DatenbankVerbindungKiste 
{
    class Program
    {
        static void Main(string[] args)
        {          
            SqliteConnectionStringBuilder connStringBuilder = new SqliteConnectionStringBuilder()
            {
                DataSource = "Kistenauflistung.db3",
                Mode = SqliteOpenMode.ReadWrite
            };
            SqliteConnection sqliteConn = new SqliteConnection(connStringBuilder.ConnectionString);
            sqliteConn.Open();

            SqliteCommand sqliteCom = sqliteConn.CreateCommand();

            string eingabe;
            uint bestimmteID;
            bool istGesuchteID = false;
            SqliteDataReader reader;
            List<Kiste> kistensammelung = new List<Kiste>();
            Random rnd = new Random();
            
            do
            {
                eingabe = Console.ReadLine().ToLower();
                switch(eingabe)
                {
                    case "r":       // read: LESEN
                        sqliteCom.CommandText = "SELECT * FROM Kiste";
                        reader = sqliteCom.ExecuteReader();

                        Console.WriteLine($"{reader.GetName(0)}\t{reader.GetName(1)}\t{reader.GetName(2)}\t{reader.GetName(3)}\n");

                        while (reader.Read())
                        {
                            Console.WriteLine($"{reader.GetString(0)}\t{reader.GetString(1)}\t\t{reader.GetString(2)}\t\t{reader.GetString(3)}");
                        }

                        reader.Close();
                        break;
                
                    case "c":      // create: ERSTELLEN
                        int idCounter = 0;
                        sqliteCom.CommandText = "SELECT MAX (ID) FROM Kiste";       //WIRD ÜBER DIE ID GESUCHT --> das "hinzufügen" einer Kiste funktioniert nicht in einer Tabelle ohne ID-Spalte!!
                        reader = sqliteCom.ExecuteReader();
                        
                        while (reader.Read())
                        {
                            idCounter = reader.GetInt32(0);           
                        }
                        reader.Close();
                        idCounter++;                       
                        sqliteCom.CommandText = $"INSERT INTO Kiste VALUES({idCounter},\t{rnd.Next(1, 1000 + 1)},\t\t{rnd.Next(1, 1000 + 1)},\t\t{rnd.Next(1, 1000 + 1)})";
                        sqliteCom.ExecuteNonQuery();

                        sqliteCom.CommandText = $"SELECT * FROM Kiste WHERE ID = {idCounter}";
                        reader = sqliteCom.ExecuteReader();

                        Console.WriteLine($"{reader.GetName(0)}\t{reader.GetName(1)}\t{reader.GetName(2)}\t{reader.GetName(3)}\n");

                        while (reader.Read())
                        {
                            Console.WriteLine($"{reader.GetString(0)}\t{reader.GetString(1)}\t\t{reader.GetString(2)}\t\t{reader.GetString(3)}");
                        }
                        Console.WriteLine($"Kiste mit der ID {idCounter} wurde hinzugefügt!");
                        reader.Close();
                        break;
                                                    
                    case "i":   // imitate: NACHBILDEN 
                        if (kistensammelung.Count == 0) //ALTERNATIVE: Die liste mit NULL überschreiben
                        {
                            sqliteCom.CommandText = "SELECT * FROM Kiste";
                            reader = sqliteCom.ExecuteReader();

                            while (reader.Read())
                            {
                                kistensammelung.Add(new Kiste 
                                    (
                                    Convert.ToInt32(reader["ID"]),
                                    Convert.ToDouble(reader["LaengeInCM"]),
                                    Convert.ToDouble(reader["BreiteInCM"]),
                                    Convert.ToDouble(reader["HoeheInCM"])
                                    ));
                                Kiste festgelegteKiste = kistensammelung.Find(kiste => kiste.ID == reader.GetInt32(0));
                                Console.WriteLine($"ID: {festgelegteKiste.ID}\tVolumen in Kubikcentimeter: {Math.Round(festgelegteKiste.VolumenInCM, 2)}");
                            }

                            reader.Close();
                        }
                        else
                        {
                            Console.WriteLine("Die Liste wurde schon einmal befüllt.");
                        }
                        break;

                    case "d":   // delete: Löschen
                        bestimmteID = 0;
                        istGesuchteID = false;
                        Console.Write("Welche Kiste willst du löschen? Wähle die ID aus: ");
                        do
                        {  
                            string idAuswahl = Console.ReadLine();
                            bool istID = UInt32.TryParse(idAuswahl, out bestimmteID);
                            if (!istID)
                            {
                                Console.WriteLine("Eingabe ist ungültig!");
                            }
                        } while (bestimmteID == 0);

                        sqliteCom.CommandText = "SELECT ID FROM Kiste";
                        reader = sqliteCom.ExecuteReader();
                        while(reader.Read())
                        {
                            if(reader.GetInt32(0) == bestimmteID)
                            {
                                istGesuchteID = true;
                            }
                        }
                        reader.Close();

                        if (istGesuchteID == true)
                        {
                            sqliteCom.CommandText = $"DELETE FROM Kiste WHERE ID = {(int)bestimmteID}";
                            sqliteCom.ExecuteNonQuery();
                            Console.WriteLine($"Die Kiste mit der ID {bestimmteID} wurde gelöscht!");
                        }
                        else
                        {
                            Console.WriteLine($"Ihre gewünschte Kiste mit der ID {bestimmteID} wurde nicht gefunden.");
                        }                    
                        break;
                                         
                    case "u":   // update: AKTUALISIREN
                        bestimmteID = 0;
                        istGesuchteID = false;
                        Console.Write("Welche Kiste willst du aktualisieren? Wähle die ID aus: ");
                        do
                        {
                            string idAuswahl = Console.ReadLine();
                            bool istZahl = UInt32.TryParse(idAuswahl, out bestimmteID);
                            if (!istZahl)
                            {
                                Console.WriteLine("Eingabe ist ungültig!");
                            }
                        } while (bestimmteID == 0);

                        sqliteCom.CommandText = "SELECT ID FROM Kiste";
                        reader = sqliteCom.ExecuteReader();
                        while (reader.Read())
                        {
                            if(reader.GetInt32(0) == bestimmteID)
                            {
                                istGesuchteID = true;
                            }
                        }
                        reader.Close();

                        if (istGesuchteID == true)
                        {
                            sqliteCom.CommandText = $"UPDATE Kiste SET LaengeInCm = {rnd.Next(1, 1000 + 1)}, BreiteInCM = {rnd.Next(1, 1000 + 1)}, HoeheInCM = {rnd.Next(1, 1000 + 1)} WHERE ID = {(int)bestimmteID}";
                            sqliteCom.ExecuteNonQuery();
                            Console.WriteLine($"Die Kiste mit der ID {bestimmteID} wurde aktualisiert.");
                        }
                        else
                        {
                            Console.WriteLine($"Ihre gewünschte Kiste mit der ID {bestimmteID} wurde nicht gefunden.");
                        }
                        break;
                        
                    default:
                        Console.WriteLine("r ~ read,\nc ~ create,\ne ~ exit,\ni ~ imitate,\nd ~ delete,\nu ~ update");
                        break;
                }

            } while (eingabe != "e");   // exit: BEENDEN

            sqliteCom.Dispose();
            sqliteConn.Dispose();
        }
    }
}

