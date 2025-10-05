using System.Collections.Generic;

namespace Autohersteller
{
    public enum Automarke
    {
        Audi,
        BMW,
        Ford,
        Mazda,
        MercedesBenz,
        Nissan,
        Opel,
        Porsche,
        Tesla,
        Toyota,
        Volkswagen
    }

    public enum Automodell
    {
        A1,
        A2,
        A3,
        i4,
        E30,
        M3,
        Fiesta,
        Focus,
        Mustang,
        MPV,
        MX_5,
        RX_7,
        AMG_GT,
        SLS,
        Vito,
        GTR,
        Leaf,
        Skyline,
        Corsa,
        GT,
        Tigra,
        Carrera_GT,
        Cayman,
        Macan,
        Cybertruck,
        Model_3,
        Model_Y,
        Aygo,
        Supra,
        Yaris,
        Golf,
        Lupo,
        Polo
    }

    class AutoInstanz
    {
        public Automarke Marke { get; private set; }
        public Automodell Modell { get; private set; }

        public AutoInstanz(Automarke marke, Automodell modell)
        {
            Marke = marke;
            Modell = modell;
        }
    }

    class AuflistungVerfügbarerAutos
    {
        public List<AutoInstanz> RegestrierteAutos { get; private set; }

        public AuflistungVerfügbarerAutos()
        {
            RegestrierteAutos = new List<AutoInstanz>();
            InitialisiereMarkeModell();
        }

        public void InitialisiereMarkeModell()
        {
            RegestrierteAutos.Add(new AutoInstanz(Automarke.Audi, Automodell.A1));
            RegestrierteAutos.Add(new AutoInstanz(Automarke.Audi, Automodell.A2));
            RegestrierteAutos.Add(new AutoInstanz(Automarke.Audi, Automodell.A3));
            RegestrierteAutos.Add(new AutoInstanz(Automarke.BMW, Automodell.i4));
            RegestrierteAutos.Add(new AutoInstanz(Automarke.BMW, Automodell.E30));
            RegestrierteAutos.Add(new AutoInstanz(Automarke.BMW, Automodell.M3));
            RegestrierteAutos.Add(new AutoInstanz(Automarke.Ford, Automodell.Fiesta));
            RegestrierteAutos.Add(new AutoInstanz(Automarke.Ford, Automodell.Focus));
            RegestrierteAutos.Add(new AutoInstanz(Automarke.Ford, Automodell.Mustang));
            RegestrierteAutos.Add(new AutoInstanz(Automarke.Mazda, Automodell.MPV));
            RegestrierteAutos.Add(new AutoInstanz(Automarke.Mazda, Automodell.MX_5));
            RegestrierteAutos.Add(new AutoInstanz(Automarke.Mazda, Automodell.RX_7));
            RegestrierteAutos.Add(new AutoInstanz(Automarke.MercedesBenz, Automodell.AMG_GT));
            RegestrierteAutos.Add(new AutoInstanz(Automarke.MercedesBenz, Automodell.SLS));
            RegestrierteAutos.Add(new AutoInstanz(Automarke.MercedesBenz, Automodell.Vito));
            RegestrierteAutos.Add(new AutoInstanz(Automarke.Nissan, Automodell.GTR));
            RegestrierteAutos.Add(new AutoInstanz(Automarke.Nissan, Automodell.Leaf));
            RegestrierteAutos.Add(new AutoInstanz(Automarke.Nissan, Automodell.Skyline));
            RegestrierteAutos.Add(new AutoInstanz(Automarke.Opel, Automodell.Corsa));
            RegestrierteAutos.Add(new AutoInstanz(Automarke.Opel, Automodell.GT));
            RegestrierteAutos.Add(new AutoInstanz(Automarke.Opel, Automodell.Tigra));
            RegestrierteAutos.Add(new AutoInstanz(Automarke.Porsche, Automodell.Carrera_GT));
            RegestrierteAutos.Add(new AutoInstanz(Automarke.Porsche, Automodell.Cayman));
            RegestrierteAutos.Add(new AutoInstanz(Automarke.Porsche, Automodell.Macan));
            RegestrierteAutos.Add(new AutoInstanz(Automarke.Tesla, Automodell.Cybertruck));
            RegestrierteAutos.Add(new AutoInstanz(Automarke.Tesla, Automodell.Model_3));
            RegestrierteAutos.Add(new AutoInstanz(Automarke.Tesla, Automodell.Model_Y));
            RegestrierteAutos.Add(new AutoInstanz(Automarke.Toyota, Automodell.Aygo));
            RegestrierteAutos.Add(new AutoInstanz(Automarke.Toyota, Automodell.Supra));
            RegestrierteAutos.Add(new AutoInstanz(Automarke.Toyota, Automodell.Yaris));
            RegestrierteAutos.Add(new AutoInstanz(Automarke.Volkswagen, Automodell.Golf));
            RegestrierteAutos.Add(new AutoInstanz(Automarke.Volkswagen, Automodell.Lupo));
            RegestrierteAutos.Add(new AutoInstanz(Automarke.Volkswagen, Automodell.Polo));
        }
    }        
}