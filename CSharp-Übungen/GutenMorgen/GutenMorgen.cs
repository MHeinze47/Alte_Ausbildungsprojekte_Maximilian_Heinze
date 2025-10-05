using System;

namespace GutenMorgen
{
    class GutenMorgen
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Bitte geben Sie Ihren Namen ein:");
            string meinName = Console.ReadLine();
            DateTime datumMitUhrzeit;
            datumMitUhrzeit = DateTime.Now;
           

            //  5 Uhr bis 11 Uhr "Guten Morgen"
            // 11 Uhr bis 18 Uhr "Guten Tag"
            // 18 Uhr bis 22 Uhr "Guten Abend"
            // 22 Uhr bis  5 Uhr "Gute Nacht"

            if (datumMitUhrzeit.Hour < 11)
            {
                Console.WriteLine("Guten Morgen " + meinName);
            }
            if (datumMitUhrzeit.Hour >= 11 && datumMitUhrzeit.Hour <18)
            {
                Console.WriteLine("Guten Tag " + meinName);
            }
            if (datumMitUhrzeit.Hour >= 18 && datumMitUhrzeit.Hour <22)
            {
                Console.WriteLine("Guten Abend " + meinName);
            }
            if (datumMitUhrzeit.Hour >= 23 && datumMitUhrzeit.Hour <5)
            {
                Console.WriteLine("Gute Nacht " + meinName);
            }

            Console.ReadKey();
        }
    }
}
