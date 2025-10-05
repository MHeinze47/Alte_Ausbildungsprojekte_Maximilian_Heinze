/* 
 * Hier versuche ich einen Controller mit CRUD Methoden einzubauen.
 * Der Aufbau wird von der Ersten Verion der Datenbankverbindung abgeleitet.
 */
using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;      // Es soll möglichst keine SQLite Nuget in Program.cs verknüpft werden!

namespace DatenbankVerbindungKisteVersion2
{
    class Program
    {
        static void Main(string[] args)
        {
            KisteController controller = new KisteController();
            controller.ChangeDatabaseConnection();
            controller.CreateDBTableKiste();
            Console.ReadKey();
        }
    }
}
