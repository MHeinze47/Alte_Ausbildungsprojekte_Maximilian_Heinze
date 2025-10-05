using System;

namespace TryCatchFinallyUebung2
{
    internal class NegativeRadiusException : Exception
    {
        public NegativeRadiusException(double kreisRadiusInCM) 
        {
            var foo = $"Ihre Eingabe {kreisRadiusInCM} darf keine negative Zahl sein";
            Console.WriteLine(foo);
        }
    }
}
