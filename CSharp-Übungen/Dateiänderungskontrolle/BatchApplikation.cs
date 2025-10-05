using clics.Batch.Core;
using clics.Tools.Core;
using System;

namespace Dateiänderungskontrolle
{
    internal class BatchApplikation : BatchBase<Parameter>
    {
        public BatchErrorLevel Run(string[] args)
        {
            var beschreibung = Application.Beschreibung();
            Console.Title = beschreibung;

            var fehlerCode = Start(beschreibung, args);
            Console.WriteLine($"{(int)fehlerCode} - {fehlerCode}");

            if (fehlerCode == BatchErrorLevel.AusnahmeFehler)
            {
                try
                {
                    var empfaenger = LeseAusnahmeMailEmpfaenger();
                    var betreff = $"Fehler im Programm {Application.Titel()}";
                    Console.WriteLine($"Ausnahme-E-Mail an {empfaenger} wird verschickt!");
                    var batchMail = new BatchMail();
                    var sendestatus = batchMail.SendLogFile(empfaenger, betreff, null, BatchException);
                    Console.WriteLine($"E-Mail gesendet. Status: {sendestatus}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex);
                }
            }

            return fehlerCode;
        }

        public override IDataStorage TechnischeVorgabe()
        {
            var storage = new DataStorage();
            var halloText = Parameter.HalloText;
            BLog.Info(halloText, ConsoleColor.Blue);
            var configWert1 = LeseKonfigurationsWert("Standardparameter", "BeispielElement1");
            var configWert2 = LeseKonfigurationsWert("Standardparameter", "BeispielElement2");
            BLog.Info($"ConfigWert 1: {configWert1}");
            BLog.Info($"ConfigWert 1: {configWert1}", ConsoleColor.Green);
            BLog.Warn($"ConfigWert 2: {configWert2}");
            return storage;
        }

        public override IDataStorage Eingabe(IDataStorage vorgabeDaten)
        {
            var storage = (DataStorage)vorgabeDaten;
            return storage;
        }

        public override IDataStorage Verarbeitung(IDataStorage eingeleseneDaten)
        {
            var storage = (DataStorage)eingeleseneDaten;
            try
            {
                var zahl = 1;
                var zero = 2;
                var ergebnis = zahl / zero;
            }
            catch (Exception e)
            {
                BLog.Error("Fehler", e);
                BatchErrorLevel = BatchErrorLevel.AusnahmeFehler;
            }

            return storage;
        }

        public override BatchErrorLevel Ausgabe(IDataStorage verarbeiteteDaten)
        {
            var storage = (DataStorage)verarbeiteteDaten;
            return BatchErrorLevel;
        }

        public override void Beenden()
        {
            Console.WriteLine("+++ BEENDEN +++ Logger wurde geschlossen!");
        }
    }
}