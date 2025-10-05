using Lagerverwaltung;

namespace LagerverwaltungNUnit
{
    public class Tests
    {
        private Kiste _kiste;
        private List<Kiste> _lager;

        [SetUp]
        public void Setup()
        {
           _lager = new List<Kiste>();
        }

        [Test]
        public void KistenVolumenBerechnen()
        {
            try
            {
                _kiste = new Kiste(1,0,3,4);
                Assert.That(_kiste.Volumen == 0, $"Das Volumen sollte 0 sein!");
            }
            catch(Exception e)
            {
                Assert.Fail(e.Message);
            }
        }

        [Test]
        public void MaßeÄndernVonKiste()
        {
            try
            {
                _kiste = new Kiste(1, 1, 2, 3);
                _kiste.MasseAendern(0, 3, 4);

                Assert.Multiple(() =>
                {
                    Assert.That(_kiste.Breite == 0, "Die Breite sollte 0 sein!");
                    Assert.That(_kiste.Laenge == 3, "Die Länge sollte 3 sein!");
                    Assert.That(_kiste.Hoehe == 4, "Die Höhe sollte 4 sein!");
                    Assert.That(_kiste.Volumen == 0, "Das Volumen sollte 0 sein!");
                });
            }
            catch (Exception e)
            {
                Assert.Fail(e.Message);
            }
        }

        [Test]
        public void MaximaleLagerKapazität()
        {
            try
            {
                for (byte i = 1; i <= 51; i++)
                {
                    if (_lager.Count >= 50)
                    {
                        Console.WriteLine("Das maximal Limit von 50 Kisten wurde erreicht.");
                        Console.WriteLine("\"Ändere\" oder \"löschen\" Sie eine Kiste.");
                        break;
                    }           
                    
                    _lager.Add(new Kiste(i, 1, 1, 1));                
                }

                Assert.That(_lager.Count, Is.EqualTo(50));            
            }
            catch(Exception e) 
            {
                Assert.Fail(e.Message);
            }  
        }

        [Test]
        public void TesteZahlenprüfer()
        {
            try
            {
                object? i = null;
                i = Program.Zahlenpruefer("1");
                bool fallbeispiel1 = i == null;
                i = Program.Zahlenpruefer("d");
                bool fallbeispiel2 = i == null;
                i = Program.Zahlenpruefer("!");
                bool fallbeispiel3 = i == null;
                i = Program.Zahlenpruefer("STRING");
                bool fallbeispiel4 = i == null;
                i = Program.Zahlenpruefer("-999999999");
                bool fallbeispiel5 = i == null;

                Assert.Multiple(() =>
                { 
                    Assert.That(fallbeispiel1, Is.False);
                    Assert.That(fallbeispiel2, Is.True);
                    Assert.That(fallbeispiel3, Is.True);
                    Assert.That(fallbeispiel4, Is.True);
                    Assert.That(fallbeispiel5, Is.True);
                });
            }
            catch(Exception e)
            {
                Assert.Fail(e.Message);
            }
        }

        [Test]
        public void TesteIDPrüfer()
        {
            try
            {
                object? i = null;
                i = Program.IDpruefer(1);
                bool fallbeispiel1 = i == null;
                i = Program.IDpruefer(null);
                bool fallbeispiel2 = i == null;
                i = Program.IDpruefer(51);
                bool fallbeispiel3 = i == null;
                i = Program.IDpruefer(50);
                bool fallbeispiel4 = i == null;

                Assert.Multiple(() =>
                {
                    Assert.That(fallbeispiel1, Is.False);
                    Assert.That(fallbeispiel2, Is.True);
                    Assert.That(fallbeispiel3, Is.True);
                    Assert.That(fallbeispiel4, Is.False);
                });
            }
            catch (Exception e)
            {
                Assert.Fail(e.Message);
            }
        }

        [Test]
        public void TesteLöschfunktion()
        {
            try
            {
                _kiste = new Kiste(1, 2, 3, 4);
                _lager.Add(_kiste);
                _kiste = new Kiste(2, 2, 3, 4);
                _lager.Add(_kiste);

                Kiste bestimmteKiste1 = _lager.Find(kiste => kiste.ID == Program.IDpruefer(1));
                Kiste bestimmteKiste2 = _lager.Find(kiste => kiste.ID == Program.IDpruefer(3));

                _lager.Remove(bestimmteKiste1);
                _lager.Remove(bestimmteKiste2);

                Assert.Multiple(() =>
                {
                    Assert.That(bestimmteKiste1 != null);
                    Assert.That(bestimmteKiste2 == null);
                    Assert.That(_lager, !Is.Empty);
                });
            }
            catch (Exception e)
            {
                Assert.Fail(e.Message);
            }
        }

        [Test]
        public void TesteAuflisten()
        {
            try
            {
                for (byte i = 1; i <= 50; i++)
                {
                    if (!_lager.Any(kiste => kiste.ID == i))
                    {
                        Console.WriteLine($"Ihre erstellte Kiste wird die folgende ID bekommen: {i}");
                        uint id = i;
                        _lager.Add(new Kiste(i, 1, 1, 1));
                    }
                }

                Program.Auflisten(_lager);
            }
            catch (Exception e)
            {
                Assert.Fail(e.Message);
            }
        }

        [Test]
        public void AutomatischeIDVergabe()
        {
            try
            {
                for (byte i = 1; i <= 50; i++)
                {
                    if (!_lager.Any(kiste => kiste.ID == i))
                    {
                        Console.WriteLine($"Ihre erstellte Kiste wird die folgende ID bekommen: {i}");
                        uint id = i;
                        _lager.Add(new Kiste(i, 1, 1, 1));
                    }
                }

                Kiste bestimmteKiste1 = _lager.Find(kiste => kiste.ID == Program.IDpruefer(1));
                Kiste bestimmteKiste2 = _lager.Find(kiste => kiste.ID == Program.IDpruefer(50));

                _lager.Remove(bestimmteKiste1);
                _lager.Remove(bestimmteKiste2);

                for (byte i = 1; i <= 50; i++)
                {
                    if (!_lager.Any(kiste => kiste.ID == i))
                    {
                        Console.WriteLine($"Ihre erstellte Kiste wird die folgende ID bekommen: {i}");
                        uint id = i;
                        _lager.Add(new Kiste(i, 2, 2, 2));
                        break;
                    }
                }

                Assert.Multiple(() =>
                {
                    Assert.That(_lager[0].ID == 2, "Das erste Element in _lager sollte am Ende die ID 2 besitzen!");
                    Assert.That(_lager[48].ID == 51, $"Schon vergebene IDs soll nicht wiederverwendet werden!\n ID des letzten Elements: {_lager[48].ID}");
                    Assert.That(_lager.Count == 49, "Es dürfen am Ende nur 49 Kisten abgespeichert sein!");
                    Assert.That(_lager.Any(x => x.ID != 0), "ID 0 ist nicht erlaubt!");
                });
            }
            catch (Exception e)
            {
                Assert.Fail(e.Message);
            }
        }
    }
}