using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media;
using Xceed.Wpf.Toolkit;

namespace TollerTextEditorMVVM
{
    public class TollerTextEditorMVVMViewModel : INotifyPropertyChanged
    {     
        private bool _istRot;
        private bool _istGruen;
        private bool _istSchwarz;
        private bool _istFett;
        private bool _istKusiv;
        private Brush _textfarbe;
        private int _textgroesse;
        private ObservableCollection<FontFamily> _fontFamilies;
        private FontFamily _bestimmteFont;
        private Color _hintergrundfarbe;
        private DateTime _datum;
        private ObservableCollection<string> _verboteneWorte;
        private ICommand _abspeichernCommand;
        private string? _textinhalt;
        private string _notiznamen;
        private Notiz _loadedNotiz;
        private bool _istKlickbar;

        public TollerTextEditorMVVMViewModel()
        {         
            IstFett = false;
            IstKusiv = false;
            IstSchwarz = true;
            Textgroesse = 20;
            Hintergrundfarbe = Colors.White;
            Datum = DateTime.Today;
            VerboteneWorte = new ObservableCollection<string> { "Hallo", "Willkommen", "Mensch" };
            AbspeichernCommand = new RelayCommand<ICommand>(Speichern, KannSpeichern);
            FontFamilies = new ObservableCollection<FontFamily>();
            foreach (FontFamily font in Fonts.SystemFontFamilies)
            {
                FontFamilies.Add(font);
            }
            BestimmteFont = new FontFamily("Arial");
            LadeNotiz();
        }

        private void Speichern(object parameter)
        {
            try
            {
                _loadedNotiz = new Notiz(IstRot, IstGruen, IstSchwarz, IstFett, IstKusiv, Textfarbe,
                                   Textgroesse, BestimmteFont, Hintergrundfarbe, Datum, Textinhalt, Notiznamen);
                SpeichereNotiz();
            }
            catch (Exception)
            {
                MessageBox.Show("Ein Fehler ist aufgetreten!");
            }
        }
        private bool KannSpeichern(object parameter)
        {
            if(!string.IsNullOrEmpty(Textinhalt))
            {
                foreach (string einVerbotenesWort in VerboteneWorte)
                {
                    int indexRückgabewert = Textinhalt.IndexOf(einVerbotenesWort, StringComparison.CurrentCultureIgnoreCase);
                    if (indexRückgabewert >= 0) 
                    {
                        IstKlickbar = false;
                        return false;
                    }
                }
            }

            IstKlickbar = true;
            return true;
        }

        public bool SpeichereNotiz()
        {
            try
            {           
                var filePath = $"{AppDomain.CurrentDomain.BaseDirectory}/notizen/";
                var filename = "Settings.clics";
                if (!Directory.Exists(filePath))
                {
                    Directory.CreateDirectory(filePath);
                }

                using (var stream = File.Create(filePath + filename))
                {
                    var serializer = new DataContractSerializer(typeof(Notiz));
                    serializer.WriteObject(stream, _loadedNotiz);
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public void LadeNotiz()
        {        
            var filePath = $"{AppDomain.CurrentDomain.BaseDirectory}notizen/Settings.clics";

            if (File.Exists(filePath))
            {
                using (var stream = File.OpenRead(filePath))
                {
                    var serializer = new DataContractSerializer(typeof(Notiz));
                    _loadedNotiz = (Notiz)serializer.ReadObject(stream);
                    IstRot = _loadedNotiz.IstRot;
                    IstGruen = _loadedNotiz.IstGruen;
                    IstSchwarz = _loadedNotiz.IstSchwarz;
                    IstFett = _loadedNotiz.IstFett;
                    IstKusiv = _loadedNotiz.IstKusiv;
                    Textfarbe = new SolidColorBrush(_loadedNotiz.Textfarbe);
                    Textgroesse = _loadedNotiz.Textgroesse;
                    FontFamilyConverter cvt = new FontFamilyConverter();
                    BestimmteFont = cvt.ConvertFromString(_loadedNotiz.BestimmteFont) as FontFamily;
                    Hintergrundfarbe = _loadedNotiz.Hintergrundfarbe;
                    Datum = _loadedNotiz.Datum;
                    Textinhalt = _loadedNotiz.Notizfeld;
                    Notiznamen = _loadedNotiz.Notiznamen;             
                }
            }
        }

        public string Notiznamen
        {
            get { return _notiznamen; }
            set
            {
                _notiznamen = value;
                NotifyPropertyChanged(nameof(Notiznamen));
            }
        }

        public string Textinhalt
        {
            get { return _textinhalt; }
            set
            {
                System.Threading.Thread.Sleep(100);
                _textinhalt = value;
                NotifyPropertyChanged(nameof(Textinhalt));
            }
        }

        public bool IstKlickbar
        {
            get { return _istKlickbar; }
            set
            {
                _istKlickbar = value;
                NotifyPropertyChanged(nameof(IstKlickbar));
            }
        }

        public ICommand AbspeichernCommand
        {
            get { return _abspeichernCommand; }
            set
            {        
                _abspeichernCommand = value;               
                NotifyPropertyChanged(nameof(AbspeichernCommand));
            }
        }

        public ObservableCollection<string> VerboteneWorte
        {
            get { return _verboteneWorte; }
            set
            {
                _verboteneWorte = value;
                NotifyPropertyChanged(nameof(VerboteneWorte));
            }
        }

        public DateTime Datum
        {
            get { return _datum; }
            set
            {
                _datum = value;
                NotifyPropertyChanged(nameof(Datum));
            }
        }

        public Color Hintergrundfarbe
        {
            get { return _hintergrundfarbe; }
            set
            {
                _hintergrundfarbe = value;
                NotifyPropertyChanged(nameof(Hintergrundfarbe));
            }
        }

        public ObservableCollection<FontFamily> FontFamilies
        {
            get { return _fontFamilies; }
            set 
            {
                _fontFamilies = value;
                NotifyPropertyChanged(nameof(FontFamilies));
            }
        }

        public FontFamily BestimmteFont
        {
            get { return _bestimmteFont; }
            set
            {
                _bestimmteFont = value;
                NotifyPropertyChanged(nameof(BestimmteFont));
            }
        }

        public int Textgroesse
        {
            get { return _textgroesse; }
            set
            {
                _textgroesse = value;
                NotifyPropertyChanged(nameof(Textgroesse));
            }
        }

        public Brush Textfarbe
        {
            get { return _textfarbe; }
            set
            {
                _textfarbe = value;
                NotifyPropertyChanged(nameof(Textfarbe));
            }
        }
        public bool IstGruen
        {
            get { return _istGruen; }
            set
            {
                _istGruen = value;
                if (value)
                {
                    Textfarbe = new SolidColorBrush(Colors.Green);
                    IstSchwarz = false;
                    IstRot = false;
                }
                NotifyPropertyChanged(nameof(IstGruen));
            }
        }

        public bool IstSchwarz
        {
            get { return _istSchwarz; }
            set
            {
                _istSchwarz = value;
                if (value)
                {
                    Textfarbe = new SolidColorBrush(Colors.Black);
                    IstGruen = false;
                    IstRot = false;
                }
                NotifyPropertyChanged(nameof(IstSchwarz));
            }
        }

        public bool IstRot
        {
            get { return _istRot; }
            set
            {
                _istRot = value;
                if (value)
                {
                    Textfarbe = new SolidColorBrush(Colors.Red);
                    IstSchwarz = false;
                    IstGruen = false;
                }
                NotifyPropertyChanged(nameof(IstRot));
            }
        }

        public bool IstFett
        {
            get { return _istFett; }
            set
            {
                _istFett = value;
                NotifyPropertyChanged(nameof(IstFett));
            }
        }

        public bool IstKusiv
        {
            get { return _istKusiv; }
            set
            {
                _istKusiv = value;
                NotifyPropertyChanged(nameof(IstKusiv));
            }
        }

        private void NotifyPropertyChanged(String info)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(info));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
/* string strExeFilePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
                string strWorkPath = Path.GetDirectoryName(strExeFilePath);
                string notizpfad = Path.Combine(strWorkPath, "Settings.clics");*/