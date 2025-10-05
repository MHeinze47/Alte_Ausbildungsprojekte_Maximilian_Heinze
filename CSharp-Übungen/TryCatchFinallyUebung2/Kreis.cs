using System;

namespace TryCatchFinallyUebung2
{
    public static class Kreis
    {
        public static double KreisflaecheBerechnen(string eingabe)
        {
            double kreisRadiusInCM = double.Parse(eingabe);
            if (kreisRadiusInCM < 0)
            {
                throw new NegativeRadiusException(kreisRadiusInCM);
            }
            double kreisFlaecheInCM2 = Math.Round(Math.PI * (kreisRadiusInCM * kreisRadiusInCM), 2);
            return kreisFlaecheInCM2;
        }
    }
}
