using System;

namespace WürfelVerteilungVersion2
{
    class Würfel
    {
        public int BestimmteZahl { get; private set; }

        public Würfel()
        {
            MöglicheZufallszahl();
        }

        private void MöglicheZufallszahl()
        {
            int min = 1;
            int max = 6;

            Random rnd = new Random();
            int bestimmteZahl = rnd.Next(min, max + 1);
            BestimmteZahl = bestimmteZahl;
        }
    }
}
