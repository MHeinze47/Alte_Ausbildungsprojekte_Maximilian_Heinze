using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KleineVererbungsübung
{
    public abstract class Variantentyp
    {
        public uint Menge { get; private set; }
        public byte Normalvariante { get; private set; }
        public byte Sportvariante { get; private set; }
        public byte Luxusvariante { get; private set; }

        public void AuswahlOption(byte variante)
        {
            switch(variante)
            {
                case 1:
                    Normalvariante = 1;
                    break;
                case 2:
                    Sportvariante = 1;
                    break;
                case 3:
                    Luxusvariante = 1;
                    break;
                default:
                    Console.WriteLine("Ihre Auswahl wurde automatisch auf 1 gesetzt.");
                    Normalvariante = 1;
                    break;
            }
        }

        public void MengenAngabe(uint menge)
        {
            Menge = menge;
        }
    }
}
