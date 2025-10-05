namespace rabatt_test
{
    public class Tests
    {
        private Rabatt _rabatt;

        [SetUp]
        public void Setup()
        {
            _rabatt = new Rabatt();
        }

        [Test]
        public void PruefeKleinbestellung()
        {
            double rabattInEuro = _rabatt.BerechneRabatt(2000);
            Assert.That(rabattInEuro == 0, "Der Rabattwert für Kleinbestellungen muss 0 betragen");
        }

        [Test]
        public void PruefeRabattstaffel()
        {
            double[] bestellwerte = new double[] { 5000, 6000, 7000, 7500, 8000, 9000 };
            double[] ergebnisse = new double[] { 50, 120, 350, 375, 720, 1800 };

            for (int i = 0; i < bestellwerte.Length; i++)
            {
                double rabattInEuro = _rabatt.BerechneRabatt(bestellwerte[i]);
                double sollInEuro = ergebnisse[i];
                Assert.That(rabattInEuro == sollInEuro, 
                              String.Format("Fehler bei {0}, Ist: {1}, Soll: {2}",
                              bestellwerte[i], rabattInEuro, sollInEuro));
            }
        }

        [Test]
        public void PruefeGrossbestellung()
        {
            double rabattInEuro = _rabatt.BerechneRabatt(20000);
            Assert.That(rabattInEuro == 4000, "Der Rabattwert für 20000 EUR muss 4000 EUR betragen");
        }

        [Test] // Code nicht zu 100% Abgedeckt, nach NugetPacket fragen für NUnit
        public void PruefeRabatt15Prozent()
        {
            bool rabattBedarfGenehmigung = _rabatt.RabattBedarfGenehmigung(15);
            Assert.That(rabattBedarfGenehmigung, "Ein Rabatt von 15 % muss nicht genehmigt werden");
        }
    }
}