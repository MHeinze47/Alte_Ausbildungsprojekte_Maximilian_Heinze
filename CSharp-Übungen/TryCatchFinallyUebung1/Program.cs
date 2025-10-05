using System;

namespace TryCatchFinallyUebung1
{
    class Program
    {
        static void Main(string[] args)
        {
            while(true)
            {
                Eingabe();
            }           
        }

        static void Eingabe()
        {
            string ersteEingabe = Console.ReadLine();
            string zweiteEingabe = Console.ReadLine();
            new Divisionueberpruefung(ersteEingabe, zweiteEingabe);
        }
    }
}
        /*
         * Schreibe eine Methode, die den Nutzer auffordert, 
         * zwei Zahlen einzugeben und diese Zahlen dividiert.
         * Verwende try/catch/finally-Blöcke, um sicherzustellen, 
         * dass die Methode ordnungsgemäß behandelt wird.
         * Behandle zum Beispiel den Fall, wenn der Nutzer eine ungültige Eingabe 
         * (Buchstabe oder 0 als Eingabe) tätigt, aber auch andere Fehler, 
         * die auftreten könnten.
         * In jedem Fall soll am Ende die Meldung „Division abgeschlossen“ angezeigt werden.
         */