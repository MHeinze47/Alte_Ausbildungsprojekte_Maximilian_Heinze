using System;

namespace TryCatchFinallyUebung1
{
    class Divisionueberpruefung
    {
        public Divisionueberpruefung(string ersteEingabe, string zweiteEingabe)
        {
            try
            {
                int zahl1 = int.Parse(ersteEingabe);
                int zahl2 = int.Parse(zweiteEingabe);
                int ergebnis = zahl1 / zahl2;
            }
            catch(DivideByZeroException e)
            {
                Console.WriteLine(e.Message);        
            }
            catch(FormatException e)
            {
                Console.WriteLine(e.Message);
            }
            catch(Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                Console.WriteLine("Division abgeschlossen");
            }
        }
    }
}
