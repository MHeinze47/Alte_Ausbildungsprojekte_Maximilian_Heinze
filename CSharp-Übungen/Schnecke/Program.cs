using System;

namespace Schnecke
{
    class Program
    {
        static void Main(string[] args)
        {
            int baumGrößeInMeter = 10;
            int positionDerSchneckeInMeter = 0;
            int tage = 0;

            do
            {
                tage++;
                positionDerSchneckeInMeter += 3;
                positionDerSchneckeInMeter -= 2;

            } while (positionDerSchneckeInMeter <= baumGrößeInMeter);

            Console.WriteLine($"Die Schnecke hat {tage} Tage gebraucht.");
            Console.ReadKey();
        }
    }
}
