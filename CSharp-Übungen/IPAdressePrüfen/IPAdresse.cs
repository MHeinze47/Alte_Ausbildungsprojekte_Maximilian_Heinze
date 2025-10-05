
using System.Diagnostics;
using System;

internal class IPAdresse
{
    private static void Main(string[] args)
    {
        //Besteht aus maximal 32 Bits
        //Diese werden in vier Blöcken(Oktetts) unterteilt
        //Die Zahlen / der Wert geht von 0 bis 255
        //Die Werte werden als Dezimalzahlen geschrieben
        //Die Oktetts müssen mit "." unterteilt und müssen hintereinander geschrieben werden
        //Die Adresse darf keine Leerzeichen enthalten
        //Die 0 und die 255 werden vorab im letzten Oktett nicht benutzt, da diese die für Netz - und Broadcast - Adresse benutzt wird

        Console.WriteLine("Gib bitte eine IP-Adresse ein: ");
        string seineIP = Console.ReadLine();

        string[] block = seineIP.Split(".");
        var anzahlBloecke = block.Length;
        
        if (anzahlBloecke != 4)  //ungleich
        {
            Console.WriteLine("Die Eingabe besteht nicht aus 4 Blöcken!");
            Console.ReadKey();
            return;
        }

        int zahl;
        bool istZahl;

        for (int i = 0; i <= 3; i++)
        {
            istZahl = int.TryParse(block[i], out zahl);
            if (!istZahl)
            {
                Console.WriteLine($"Der Text '{block[i]}' im {i + 1}. Block ist keine Zahl");
                Console.ReadKey();
                return;
            }
            if (i == 3)
            {
                if (zahl > 254 || zahl < 1)
                {
                    Console.WriteLine($"Die Zahl {zahl} im vierten Block ist kleiner als 1 oder größer als 254");
                    Console.ReadKey();
                    return;
                }
            }
            if (zahl > 255 || zahl < 0)
            {
                Console.WriteLine($"Die Zahl {zahl} im {i}. Block ist kleiner als 0 oder größer als 255");
                Console.ReadKey();
                return;
            }
        }
  
        if (seineIP.Contains(" "))
        {
            Console.WriteLine("Die Eingabe enthält ein oder mehrere Leerzeichen");
            Console.ReadKey();
            return;
        }
        Console.WriteLine("Die Eingabe ist korrekt!"); 
        Console.ReadKey();

    }   // anzahle der zahlen im block nachfragen

}