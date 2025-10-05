using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace wpfRechner
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string zweiteEingabe = "";
        private string eingabe = "";
        private char? bestimmterOperator;
        private int? ersteZahl;
        private int? zweiteZahl;
        private double ergebnis;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void ZifferButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            Fussanzeige.Content = $"{button.Content} wurde gedrückt";

            if (eingabe.Length < 6 && bestimmterOperator == null)
            {
                eingabe += button.Content;
                ersteZahl = int.Parse(eingabe);
                AktualisiereKopfanzeige();
                return;
            }

            if (bestimmterOperator != null & zweiteEingabe.Length < 6)
            {
                zweiteEingabe += button.Content;
                zweiteZahl = int.Parse(zweiteEingabe);
                AktualisiereKopfanzeige();
                return;
            }
        }

        private void GleichzeichenButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            Fussanzeige.Content = $"{button.Content} wurde gedrückt";

            if (bestimmterOperator == '+')
            {
                ergebnis = Math.Round((double)ersteZahl + (double)zweiteZahl, 4);
                Kopfanzeige.Content = ergebnis;
            }
            else if (bestimmterOperator == '-')
            {
                ergebnis = Math.Round((double)ersteZahl - (double)zweiteZahl, 4); 
                Kopfanzeige.Content = ergebnis;
            }
            else if (bestimmterOperator == '/')
            {
                ergebnis = Math.Round((double)ersteZahl / (double)zweiteZahl, 4); 
                Kopfanzeige.Content = ergebnis;
            }
            else if (bestimmterOperator == 'X')
            {
                ergebnis = Math.Round((double)ersteZahl * (double)zweiteZahl, 4);
                Kopfanzeige.Content = ergebnis;
            }
        }

        private void OperatorButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;

            if (ersteZahl == null)
            {
                MessageBox.Show("Zuerst wird eine Zahl und dann ein Operator benutzt!");
                return;
            }

            if (ergebnis != 0)
            {
                ersteZahl = (int)ergebnis;
                zweiteEingabe = "";
                zweiteZahl = null;
                ergebnis = 0;
                Fussanzeige.Content = $"{button.Content} wurde gedrückt";
                bestimmterOperator = button.Content.ToString()[0];
                AktualisiereKopfanzeige();
                return;
            }

            Fussanzeige.Content = $"{button.Content} wurde gedrückt";
            bestimmterOperator = button.Content.ToString()[0];
            AktualisiereKopfanzeige();
        }

        private void LoeschButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            Fussanzeige.Content = $"{button.Content} wurde gedrückt";

            Kopfanzeige.Content = "";
            eingabe = "";
            zweiteEingabe = "";
            ersteZahl = null;
            zweiteZahl = null;
            bestimmterOperator = null;
            ergebnis = 0;
        }

        private void AktualisiereKopfanzeige()
        {
            Kopfanzeige.Content = $"{ersteZahl} {bestimmterOperator} {zweiteZahl}";
        }
    }
}
