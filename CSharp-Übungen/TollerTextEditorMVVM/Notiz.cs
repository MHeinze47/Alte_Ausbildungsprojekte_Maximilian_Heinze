using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using System.Windows.Media;

namespace TollerTextEditorMVVM
{
    [Serializable]
    public class Notiz
    {
        public bool IstRot;
        public bool IstGruen;
        public bool IstSchwarz;
        public bool IstFett;
        public bool IstKusiv;
        public Color Textfarbe; 
        public int Textgroesse;
        public string BestimmteFont;
        public Color Hintergrundfarbe;
        public DateTime Datum;
        public string Notizfeld;
        public string Notiznamen;    

        public Notiz(bool istRot, bool istGruen, bool istSchwarz, bool istFett, bool istKusiv, Brush textfarbe, int textgroesse, 
                     FontFamily bestimmteFont, Color hintergrundfarbe, DateTime datum, string notizfeld, string notiznamen)
        {
            IstRot = istRot;
            IstGruen = istGruen;
            IstSchwarz = istSchwarz;
            IstFett = istFett;
            IstKusiv = istKusiv;
            SolidColorBrush convertierteTextfarbe = (SolidColorBrush) textfarbe;
            Textfarbe = convertierteTextfarbe.Color;
            Textgroesse = textgroesse;        
            BestimmteFont = bestimmteFont.FamilyNames.FirstOrDefault().Value;
            Hintergrundfarbe = hintergrundfarbe;
            Datum = datum;
            Notizfeld = notizfeld;
            Notiznamen = notiznamen;
        }
    }
}
