using System;

namespace TryCatchFinallyUebung2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Geben Sie bitte einen nummerischen Wert für den Kreisradius in cm ein:");
            while(true)
            {
                EVA();
            }
        }

        static void EVA()
        {
            string eingabe = Console.ReadLine();           
            try
            {
                double kreisFlaecheInCM2 = Kreis.KreisflaecheBerechnen(eingabe);
                Console.WriteLine($"{kreisFlaecheInCM2} cm²");
            }
            catch (FormatException)
            {
                Console.WriteLine($"Ihre Eingabe {eingabe} ist keine Zahl");
            }
            catch (NegativeRadiusException)
            { }
            catch (Exception e)
            {
                Console.WriteLine($"Error: {e.Message}");
            }
            finally
            {
                Console.WriteLine("Division abgeschlossen");
            }
        }
    }
}
