using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
// ZUSATZ: Eine Anmeldung (mit Benutzername, Passwort) zwingen, wenn man sich verbinden möchte! Eine Zugriffsbeschränkung wird dazu programmiert.
// ZUSATZ: Extra Methoden (Login, Logout). CreateDatabaseConnection wird zu Login.

namespace DatenbankVerbindungKisteVersion2
{
    class KisteController 
    {
        // Variablen erstellen, wo nur der Controller zugriff hat? (private)
        private SqliteConnection sqliteConn;
        private SqliteCommand    sqliteCom;
        private SqliteDataReader sqliteReader;
        private Random           rnd = new Random();
        private List<Kiste>      kistensammelung = new List<Kiste>();

        public void ChangeDatabaseConnection()
        {
            try
            {
                if(sqliteCom != null)
                    sqliteCom.Dispose();
                if (sqliteConn != null)
                    sqliteConn.Dispose();

                Console.WriteLine("Nennen Sie den kompletten Namen der Datenbank-Datei:\t z.B. \"test.db3\"");
                string connDataSource = Console.ReadLine();

                SqliteConnectionStringBuilder connStringBuilder = new SqliteConnectionStringBuilder()
                {
                    DataSource = $"{connDataSource}",
                    Mode = SqliteOpenMode.ReadWrite
                };
                sqliteConn = new SqliteConnection(connStringBuilder.ConnectionString);

                sqliteConn.Open();
                sqliteCom = sqliteConn.CreateCommand();
            }   // Der Connectionstring wird übernommen und wirft keine Exception. Somit bleibt die sqliteCom null.
            catch (SqliteException e)
            {
                Console.WriteLine(e.Message);
            }
        }
        public void OpenDatabaseConnection()
        {
            try
            {
                SqliteConnectionStringBuilder connStringBuilder = new SqliteConnectionStringBuilder()
                {
                    DataSource = "KistenauflistungV2.db3",
                    Mode = SqliteOpenMode.ReadWrite
                };
                sqliteConn = new SqliteConnection(connStringBuilder.ConnectionString);

                sqliteConn.Open();
                sqliteCom = sqliteConn.CreateCommand();
            }
            catch (SqliteException e)
            {
                Console.WriteLine(e.Message);
            }
        }
 
        public void CreateDBTableKiste()
        {
            try
            {
                bool istTabelleKiste = false;
                sqliteCom.CommandText = "SELECT name AS tblName FROM sqlite_master WHERE type = 'table'";
                sqliteReader = sqliteCom.ExecuteReader();
                while (sqliteReader.Read())
                {
                    if (sqliteReader.GetString(0) == "Kiste")
                    {
                        istTabelleKiste = true;
                    }
                }
                sqliteReader.Close();

                if (istTabelleKiste != true)
                {
                    sqliteCom.CommandText = "CREATE TABLE Kiste(ID integer PRIMARY KEY NOT NULL, LaengeInCM double, BreiteInCM double, HoeheInCM double)";
                    sqliteCom.ExecuteNonQuery();
                    Console.WriteLine("Eine neue Tabelle namens Kiste wurde erstellt.");
                }
                else
                {
                    Console.WriteLine("Sie haben schon eine Tabelle namens Kiste.");
                }
            }
            catch(NullReferenceException e)
            {
                Console.WriteLine(e.Message);
            }
            catch(Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                sqliteReader.Close();
            }
        }

        public void CreateKisteRow()
        {
            try
            {
            
            }
            catch (SqliteException e)
            {
                Console.WriteLine(e.Message);
            }
        }

        public void ReadKisteRow()
        {
            try
            {

            }
            catch (SqliteException e)
            {
                Console.WriteLine(e.Message);
            }
        }

        public void UpdateKisteRow()
        {
            try
            {

            }
            catch (SqliteException e)
            {
                Console.WriteLine(e.Message);
            }
        }

        public void DeleteKisteRow()
        {
            try
            {

            }
            catch (SqliteException e)
            {
                Console.WriteLine(e.Message);
            }
        }

        public void CreateDBRow()
        {
            try
            {
                int idCounter = 0;
                sqliteCom.CommandText = "SELECT MAX (ID) FROM Kiste";   //WIRD ÜBER DIE ID GESUCHT --> das "hinzufügen" einer Kiste funktioniert nicht in einer Tabelle ohne ID-Spalte!!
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
            }
            catch (SqliteException e)
            {
                Console.WriteLine(e.Message);
            }
            catch (InvalidOperationException e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                sqliteReader.Close();
            }
        }
        // ZUSATZ: Anstatt das die ganze Tabelle ausgelesen wird, muss man die SELECT-Anweisung selbst schreiben.       ODER
        // ZUSATZ: Es wird vorgegeben, wie man die Tabelle auslesen kann.
        public void ReadDBRows()
        {
            try
            {            
                sqliteCom.CommandText = "SELECT * FROM Kiste"; //TODO: sqliteCom war null
                sqliteReader = sqliteCom.ExecuteReader();

                Console.WriteLine($"{sqliteReader.GetName(0)}\t{sqliteReader.GetName(1)}\t{sqliteReader.GetName(2)}\t{sqliteReader.GetName(3)}\n");

                while (sqliteReader.Read())
                {
                    Console.WriteLine($"{sqliteReader.GetString(0)}\t{sqliteReader.GetString(1)}\t\t{sqliteReader.GetString(2)}\t\t{sqliteReader.GetString(3)}");
                }
            }
            catch(Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                sqliteReader.Close();
            }
        }

        public void UpdateDBRow(uint bestimmteID)
        {
            try
            {
                bool istGesuchteID = false;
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
            }
            catch (SqliteException e)
            {
                Console.WriteLine(e.Message);
            }
            catch (InvalidOperationException e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                sqliteReader.Close();
            }
        }

        public void DeleteDBRow(uint bestimmteID)
        {
            try
            {
                bool istGesuchteID = false;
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
            }
            catch (SqliteException e)
            {
                Console.WriteLine(e.Message);
            }
            catch (InvalidOperationException e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                sqliteReader.Close();
            }
        }
    }
}
