using System;
using System.Linq;

namespace BedingungenUndSchleifen   //Dateinname immer gleich Klassenname
{
    class BedingungenUndSchleifen
    {
        static void Main(string[] args)
        {

            /*
             * Variante 1
             */

            // Bedingungen (Verzweigungen)
            bool istDienstag = DateTime.Today.DayOfWeek == DayOfWeek.Tuesday;   // Zuweisung
            bool istMittwoch = DateTime.Today.DayOfWeek == DayOfWeek.Wednesday;   // Zuweisung
            bool istFreitag = DateTime.Today.DayOfWeek == DayOfWeek.Friday;   // Zuweisung
            bool istSamstag = DateTime.Today.DayOfWeek == DayOfWeek.Saturday;   // Zuweisung

            if (istDienstag)   // immer Boolean (bool)
            {
                Console.WriteLine("Heute ist Dienstag.");
            }
            else if (istMittwoch)
            {
                Console.WriteLine("Heute ist Mittwoch.");
            }
            else
            {
                Console.WriteLine("Heute ist weder Dienstag noch Mittwoch.");
            }

            /*
             * Variante 2
             */

            if (DateTime.Today.DayOfWeek == DayOfWeek.Saturday || DateTime.Today.DayOfWeek == DayOfWeek.Sunday)   // 3 Bools inne 
            {
                Console.WriteLine("Es ist Wochenende!");
            }
            else
            {
                Console.WriteLine("Du musst leider arbeiten.");
            }

            /*
             *  switch-case
             */

            switch (DateTime.Today.DayOfWeek)                // Verzweigung: Bedingung gilt immer bis ein break kommt
            {
                case DayOfWeek.Wednesday:
                    Console.WriteLine("Heute ist Mitwoch");
                    break;
                case DayOfWeek.Friday:
                    Console.WriteLine("Heute ist Mitwoch");
                    break;
                case DayOfWeek.Saturday:
                case DayOfWeek.Sunday:
                    Console.WriteLine("Heute ist Wochenende");
                    break;
                default:
                    Console.WriteLine("Heute ist " + DateTime.Today.ToString("dddd"));
                    break;
            }

            // Schleifen

            istDienstag = false;   // Zuweisung


            // kopfgesteuert
            while(istDienstag)
            {
                istDienstag = false;   // Zuweisung
            }

            istDienstag = false;   // Zuweisung


            // fußgesteuert
            do
            {
                istDienstag = false;   // Zuweisung
            }
            while (istDienstag);

            Console.WriteLine("For-Schleife");

            for (int i= 10; i < 1000; i = i + 10) //3 Attribute; 1=Startwert; 2=Bedingung; 3=veränderung
            {
                Console.WriteLine(i);
            }

            Console.WriteLine("Foreach-Schleife");

            string[] elemente = { "Maxi", "Müco", "Matze", "René" };
            foreach (string element in elemente) 
            {
                if (!element.StartsWith("M"))
                {
                    Console.WriteLine(element);
                }
            }


            //Selektiert alles was mit M startet aus innerhalb der foreach-Bedingung
            foreach (string element in elemente.Where(i => !i.StartsWith("M")))   
            {
                Console.WriteLine(element);
            }

            // Beenden
            Console.ReadKey();
        }
    }
}
