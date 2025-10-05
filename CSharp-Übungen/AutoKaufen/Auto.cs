using System;
using Autohersteller;

namespace AutoKaufen
{
    class Auto
    {
        public string Kennzeichen { get; private set; }       
        public AutoInstanz BestimmterNeuwagen { get; private set; } 

        public Auto(Automarke bestimmteMarke, Automodell bestimmtesModell)
        {        
            NeuwagenVonHersteller(bestimmteMarke, bestimmtesModell);
        }

        public void NeuwagenVonHersteller(Automarke bestimmteMarke, Automodell bestimmtesModell)
        {
            AutoInstanz bestimmterNeuwagen = new(bestimmteMarke, bestimmtesModell);
            BestimmterNeuwagen = bestimmterNeuwagen;
            return;
        }

        public void AutoBekommtKennzeichen(string kennzeichen)
        {   
            if (string.IsNullOrWhiteSpace(kennzeichen))
            {
                Console.WriteLine("Sie brauchen ein Kennzeichen, um fahren zu können.");
            }
            else
            {
                Kennzeichen = kennzeichen;
                Console.WriteLine($"Das Kennzeichen {Kennzeichen} wurde für den {BestimmterNeuwagen.Marke} {BestimmterNeuwagen.Modell} angemeldet.");
            }
        }
    }
}