using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatenbankVerbindungKisteVersion2
{
    internal class Schmierzettel
    {
        //////////////////////////////////////////////////////////////////////////////* Unten ist alter Code */////////////////////////////////////////////////////////////////////////////////////////////// 

        private void UnnötigerCode()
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
            SqliteDataReader sqliteReader;
            List<Kiste> kistensammelung = new List<Kiste>();
            Random rnd = new Random();

            do
            {
                eingabe = Console.ReadLine().ToLower();
                switch (eingabe)
                {
                    case "r":       // read: LESEN
                        sqliteCom.CommandText = "SELECT * FROM Kiste";
                        sqliteReader = sqliteCom.ExecuteReader();

                        Console.WriteLine($"{sqliteReader.GetName(0)}\t{sqliteReader.GetName(1)}\t{sqliteReader.GetName(2)}\t{sqliteReader.GetName(3)}\n");

                        while (sqliteReader.Read())
                        {
                            Console.WriteLine($"{sqliteReader.GetString(0)}\t{sqliteReader.GetString(1)}\t\t{sqliteReader.GetString(2)}\t\t{sqliteReader.GetString(3)}");
                        }

                        sqliteReader.Close();
                        break;

                    case "c":      // create: ERSTELLEN
                        int idCounter = 0;
                        sqliteCom.CommandText = "SELECT MAX (ID) FROM Kiste";       //WIRD ÜBER DIE ID GESUCHT --> das "hinzufügen" einer Kiste funktioniert nicht in einer Tabelle ohne ID-Spalte!!
                        sqliteReader = sqliteCom.ExecuteReader();

                        while (sqliteReader.Read())
                        {
                            idCounter = sqliteReader.GetInt32(0);
                        }
                        sqliteReader.Close();
                        idCounter++;
                        sqliteCom.CommandText = $"INSERT INTO Kiste VALUES({idCounter},\t{rnd.Next(1, 1000 + 1)},\t\t{rnd.Next(1, 1000 + 1)},\t\t{rnd.Next(1, 1000 + 1)})";
                        sqliteCom.ExecuteNonQuery();

                        sqliteCom.CommandText = $"SELECT * FROM Kiste WHERE ID = {idCounter}";
                        sqliteReader = sqliteCom.ExecuteReader();

                        Console.WriteLine($"{sqliteReader.GetName(0)}\t{sqliteReader.GetName(1)}\t{sqliteReader.GetName(2)}\t{sqliteReader.GetName(3)}\n");

                        while (sqliteReader.Read())
                        {
                            Console.WriteLine($"{sqliteReader.GetString(0)}\t{sqliteReader.GetString(1)}\t\t{sqliteReader.GetString(2)}\t\t{sqliteReader.GetString(3)}");
                        }
                        Console.WriteLine($"Kiste mit der ID {idCounter} wurde hinzugefügt!");
                        sqliteReader.Close();
                        break;

                    case "i":   // imitate: NACHBILDEN 
                        if (kistensammelung.Count == 0) //ALTERNATIVE: Die liste mit NULL überschreiben
                        {
                            sqliteCom.CommandText = "SELECT * FROM Kiste";
                            sqliteReader = sqliteCom.ExecuteReader();

                            while (sqliteReader.Read())
                            {
                                kistensammelung.Add(new Kiste
                                    (
                                    Convert.ToUInt32(sqliteReader["ID"]),
                                    Convert.ToUInt32(sqliteReader["LaengeInCM"]),
                                    Convert.ToUInt32(sqliteReader["BreiteInCM"]),
                                    Convert.ToUInt32(sqliteReader["HoeheInCM"])
                                    ));
                                Kiste festgelegteKiste = kistensammelung.Find(kiste => kiste.ID == sqliteReader.GetInt32(0));
                                Console.WriteLine($"ID: {festgelegteKiste.ID}\tVolumen in Kubikcentimeter: {festgelegteKiste.VolumenInCM}");
                            }

                            sqliteReader.Close();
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
                        sqliteReader = sqliteCom.ExecuteReader();
                        while (sqliteReader.Read())
                        {
                            if (sqliteReader.GetInt32(0) == bestimmteID)
                            {
                                istGesuchteID = true;
                            }
                        }
                        sqliteReader.Close();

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
                        sqliteReader = sqliteCom.ExecuteReader();
                        while (sqliteReader.Read())
                        {
                            if (sqliteReader.GetInt32(0) == bestimmteID)
                            {
                                istGesuchteID = true;
                            }
                        }
                        sqliteReader.Close();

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