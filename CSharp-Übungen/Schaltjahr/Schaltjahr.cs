using System;

namespace Schaltjahr
{
    class Schaltjahr
    {
        //Schaltjahr:
        //Der Anwender soll dazu aufgefordert werden, eine vierstellige Jahreszahl einzugeben.
        //Das Programm prüft daraufhin, ob das eingegebene Jahr ein Schaltjahr ist.
        //Regeln:
        //Die Jahreszahl ist durch 4 teilbar;
        //Die Jahreszahl ist nicht durch 100 teilbar;
        //Die Jahreszahl ist aber durch 400 teilbar;

        static void Main(string[] args)
        {
            int zahl;   

            Console.WriteLine("Geben Sie bitte ihre gewünschte Jahreszahl ein:");
            string jahreszahl = Console.ReadLine();

            bool istZahl = int.TryParse(jahreszahl, out zahl);    

            if (!istZahl)
            {
                Console.WriteLine("Bitte geben Sie NUR eine Zahlenketten ein!");
                Console.ReadKey();
            }
            else
            {
                int rest = zahl % 4;
                bool istSchaltjahr = (rest == 0);

                if (!istSchaltjahr)
                {
                    Console.WriteLine("Das gewünschte Jahr ist kein Schaltjahr, weil es nicht durch 4 teilbar ist!");
                    Console.ReadKey();
                    return;
                }
                rest = zahl % 400;
                istSchaltjahr = (rest == 0);
                if (istSchaltjahr)
                {
                    Console.WriteLine("Das gewünschte Jahr ist ein Schaltjahr, weil es durch 400 teilbar ist!");
                    Console.ReadKey();
                    return;
                }
                rest = zahl % 100;
                istSchaltjahr = (rest != 0);
                if (!istSchaltjahr)
                {
                    Console.WriteLine("Das gewünschte Jahr ist kein Schaltjahr, weil es durch 100 teilbar ist!");
                    Console.ReadKey();
                    return;
                }                

                Console.WriteLine("Das Jahr " + jahreszahl + " ist ein Schaltjahr!");
                Console.ReadKey();
                       
            }     
        }
    }
}
