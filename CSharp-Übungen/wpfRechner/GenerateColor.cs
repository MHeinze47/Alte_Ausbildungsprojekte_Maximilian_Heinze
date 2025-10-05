using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows;

namespace wpfRechner
{
    public static class GenerateColor
    {
        static Random _random = new Random();
        public static SolidColorBrush BestimmteFarbe 
        {
            get
            {
                return CreateColor();
            }
        }

        static GenerateColor()
        {
            
        }

        private static SolidColorBrush CreateColor()
        {
            SolidColorBrush brush = new SolidColorBrush(Color.FromRgb((byte)_random.Next(1, 255), 
                          (byte)_random.Next(1, 255), (byte)_random.Next(1, 255)));
            return brush;
        }
    }
}
