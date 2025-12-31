using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using static WpfApprentissage.Utils.Dessins.Dessin;

namespace WpfApprentissage.Couleurs
{
    //public enum CouleurGraphique
    //{
    //    Noir,
    //    Rouge,
    //    Vert,
    //    Bleu,
    //    Jaune,
    //    Gris,
    //    Blanc,
    //    Beige,
    //    Transparent,
    //    ConnexionsColor
    //}
    public class Couleur
    {
        public static Brush IniBrush(int c)
        {
            Brush brush;
            switch (c)
            {
                case 0: //Noir
                    brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#000000"));
                    break;
                case 1: //Blanc
                    brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ffffffff"));
                    break;
                case 2: //Rouge
                    brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ffff0000"));
                    break;
                case 3: //Vert
                    brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#000000"));
                    break;
                case 4: //Bleu
                    brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#000000"));
                    break;
                case 5: //Jaune
                    brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#000000"));
                    break;
                case 6:
                    brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#000000"));
                    break;
                case 7:
                    brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#000000"));
                    break;
                case 8:
                    brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#000000"));
                    break;
                case 10: //ConnexionsColor
                    brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#34AAAA33"));
                    break;
                case 11: //FondCompoColor
                    brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#54AAAA33"));
                    break;
                case 12: //Transparent
                    brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#00000000"));
                    break;
                case 13: //Maron foncé
                    brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF260202"));
                    break;
                //case 11: //FondCompoColor
                //    brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#54AAAA33"));
                //    break;
                //case 12: //Transparent
                //    brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#00000000"));
                //    break;
                //case 13: //Maron foncé
                //    brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF260202"));
                //    break;


                default:
                    brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#BFC6BDBD"));
                    break;
            }
            return brush;
        }

    }
        
    //    public static class CouleurHelper
    //{

    //    public static Brush ToBrush(CouleurGraphique couleur)
    //    {
    //        return couleur switch
    //        {
    //            CouleurGraphique.Noir => Brushes.Black, //0
    //            CouleurGraphique.Rouge => Brushes.Red,  //1
    //            CouleurGraphique.Vert => Brushes.Green, //2
    //            CouleurGraphique.Bleu => Brushes.Blue,
    //            CouleurGraphique.Jaune => Brushes.Yellow,   //4
    //            CouleurGraphique.Gris => Brushes.Gray,
    //            CouleurGraphique.Blanc => Brushes.White,    //6
    //            CouleurGraphique.Beige => Brushes.Beige,
    //            CouleurGraphique.Transparent => Brushes.Transparent,
    //            //CouleurGraphique.Custom => Brushes.,

    //            CouleurGraphique.ConnexionsColor => Brushes.Blue,
    //            //CouleurGraphique.CoulFondCmpo => Brushes.Blue,

    //            //< Color x:Key = "SolidColorBrushColor1" >#FFC6BDBD</Color>
    //            //CouleurGraphique.Transparent => Brushes.Transparent,
    //            //SolidColorBrush Color= ConnexionsColor
    //            _ => Brushes.Black
    //        };
    //    }
    //    public static Brush FromResource(string resourceKey)
    //    {
    //        if (Application.Current.Resources[resourceKey] is SolidColorBrush brush)
    //            return brush;

    //        if (Application.Current.Resources[resourceKey] is Color color)
    //            return new SolidColorBrush(color);

    //        return Brushes.Black; // fallback
    //    }
    //    //public static Brush ToBrush(CouleurGraphique couleur, Color? customColor = null)
    //    //{
    //    //    //return couleur switch
    //    //    //{
    //    //    //    CouleurGraphique.Custom => new SolidColorBrush(customColor ?? Colors.Black),
    //    //    //    _ => ToBrush(couleur)
    //    //    //};
    //    //}



    }

