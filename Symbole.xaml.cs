using System.Drawing;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes; // Ajoutez cette directive using en haut du fichier
using WpfApprentissage.Utils.Dessins;
using WpfApprentissage.Utils.MtdDtm;
using static WpfApprentissage.Couleurs.Couleur;
using Point = System.Windows.Point;

namespace WpfApprentissage
{
    /// <summary>
    /// Logique d'interaction pour Symbole.xaml
    /// </summary>
    
    public partial class Symbole : Window
    {

        
        public Symbole()
        {
            InitializeComponent();
        }
        private void RetAcceuil(object sender, RoutedEventArgs e)
        {
            this.Owner.Show();  // réaffiche Accueil
            this.Close();
        }
        public static Canvas DecodeChaineGraphic(string texte)
        {
            Canvas canCompo = new();

            char[] sep = [','];
            string[] subs = texte.Split(sep, StringSplitOptions.TrimEntries);
            string titre;
            string SousTitre;
            string[] xx = new string[] { "0", "0", "0" };

            //string L = "";
            int numTitre = 0;

            while (numTitre < 1000)
            {
                titre = subs[numTitre];
                switch (titre)
                {
                    case "PA":
                        //MessageBox.Show($"{subs[numTitre]}");
                        numTitre++;
                        SousTitre = subs[numTitre];

                        double[] dPA = SepareSousPara(SousTitre);
                        canCompo.Children.Add(Dessin.PastilleRonde(dPA[0], dPA[1], dPA[2], dPA[3], dPA[4], dPA[5]));


                        break;

                    case "LH":
                        //MessageBox.Show($"{subs[numTitre]}");
                        numTitre++;
                        SousTitre = subs[numTitre];

                        double[] dLH = SepareSousPara(SousTitre);
                        canCompo.Children.Add(Dessin.LineH(dLH[0], dLH[1], dLH[2], dLH[3], dLH[4]));


                        break;

                    case "LV":
                        //MessageBox.Show($"{subs[numTitre]}");

                        numTitre++;
                        SousTitre = subs[numTitre];
                        double[] dLV = SepareSousPara(SousTitre);
                        canCompo.Children.Add(Dessin.LineV(dLV[0], dLV[1], dLV[2], dLV[3], dLV[4]));


                        break;

                    case "LA":
                        //MessageBox.Show($"{subs[numTitre]}");
                        numTitre++;
                        SousTitre = subs[numTitre];

                        double[] dLA = SepareSousPara(SousTitre);
                        canCompo.Children.Add(Dessin.LineA(dLA[0], dLA[1], dLA[2], dLA[3], dLA[4], dLA[5]));


                        break;

                    case "RE":
                        //MessageBox.Show($"{subs[numTitre]}");

                        numTitre++;
                        SousTitre = subs[numTitre];
                        double[] dRE = SepareSousPara(SousTitre);
                        canCompo.Children.Add(Dessin.Rect(dRE[0], dRE[1], dRE[2], dRE[3], dRE[4], dRE[5], dRE[6], dRE[7]));


                        break;

                    case "RS":
                        //MessageBox.Show($"{subs[numTitre]}");

                        numTitre++;
                        SousTitre = subs[numTitre];
                        double[] dRS = SepareSousPara(SousTitre);
                        Brush brush = IniBrush(1);
                        canCompo.Children.Add(Dessin.RectS(dRS[0], dRS[1], dRS[2], dRS[3], dRS[4], dRS[5], dRS[6], dRS[7]));

                        break;

                    case "PL":
                        //MessageBox.Show($"{subs[numTitre]}");

                        numTitre++;
                        SousTitre = subs[numTitre];
                        double[] dPL = SepareSousPara(SousTitre);      //xxSP[6]                               string r, string e, string c, string f
                        canCompo.Children.Add(Dessin.POlY(dPL[0], dPL[1], dPL[2], dPL[3], dPL[4], dPL[5], dPL[6], dPL[8], dPL[9]));

                        break;

                    case "NT":
                        numTitre++;
                        SousTitre = subs[numTitre];
                        double[] dTX = SepareSousPara(SousTitre); // expected: [0]=x, [1]=y, [2]=fontSize, [3]=text
                        double Xt = Conversion.mtd(dTX[0]);
                        double Yt = Conversion.mtd(dTX[1]);

                        //string fontStr = dTX[2];
                        double numTxt = dTX[2];
                        //TrouveTexte(numTxt, out string textStr);


                        TextBlock txtCompo = new()
                        {
                            Text = "textStr",
                            //FontSize = int.Parse(dTX[2]),   //'fontSize,
                            FontStyle = FontStyles.Italic,
                            FontWeight = FontWeights.Bold,
                        };

                        Canvas.SetLeft(txtCompo, Xt);
                        Canvas.SetTop(txtCompo, Yt);
                        canCompo.Children.Add(txtCompo);
                        break;

                    case "TC":
                        //MessageBox.Show($"{subs[numTitre]}");
                        numTitre++;
                        SousTitre = subs[numTitre];
                        double[] dTC = SepareSousPara(SousTitre);
                        //                                   X,       Y,       R,       P,       A,       F,      TX
                        canCompo.Children.Add(Dessin.TC(dTC[0], dTC[1], dTC[2], dTC[3], dTC[4], dTC[5], dTC[6], dTC[7], dTC[8], dTC[9]));

                        break;

                    case "SP":
                        //MessageBox.Show($"{subs[numTitre]}");
                        numTitre++;
                        SousTitre = subs[numTitre];
                        double[] dSP = SepareSousPara(SousTitre);
                        //                                   X,       Y,       X1,      Y1,      X2,      Y2,      e,       c
                        canCompo.Children.Add(Dessin.SP(dSP[0], dSP[1], dSP[2], dSP[3], dSP[4], dSP[5], dSP[6], dSP[7], dSP[8]));

                        break;

                    case "F":
                        numTitre = 1000;  // pour sortir de la boucle
                        break;

                    default:
                        MessageBox.Show($"erreur {numTitre}");
                        break;
                }
                numTitre++;
            }



            return canCompo;

        }

        public static double[] SepareSousPara(string SousTitre)
        {
            SousTitre = SousTitre + ";0;1;2;3";
            char[] sep2 = new char[] { ';' };

            string[] subs2 = SousTitre.Split(sep2, StringSplitOptions.TrimEntries);
            double[] val = new double[subs2.Length];
            for (int i = 0; i < subs2.Length; i++)
            {
                if (double.TryParse(subs2[i], NumberStyles.Any, CultureInfo.InvariantCulture, out double parsedValue))
                {
                    val[i] = parsedValue;
                }
                else
                {
                    val[i] = 0; // Valeur par défaut en cas d'échec de la conversion
                }
            }

            return val;
        }
    }
    public class SymboleFactory
    {
        public static Canvas CreateSymbole(string GTEXTE)
        {
            Canvas canCompo = new Canvas
            {
                Width = 120,
                Height = 80,
                Background = Brushes.Transparent
            };

            canCompo.Children.Add(Symbole.DecodeChaineGraphic(GTEXTE));

            // Transformations (zoom + rotation)
            TransformGroup tg = new TransformGroup();
            ScaleTransform st = new ScaleTransform(1, 1);
            RotateTransform rt = new RotateTransform(0);
            tg.Children.Add(st);
            tg.Children.Add(rt);
            canCompo.RenderTransform = tg;
            canCompo.RenderTransformOrigin = new System.Windows.Point(0.5, 0.5);

            // Rectangle de sélection (halo)
            System.Windows.Shapes.Rectangle selectionRect = new System.Windows.Shapes.Rectangle
            {
                Width = (int)canCompo.Width,
                Height = (int)canCompo.Height,
                Stroke = Brushes.Blue,
                StrokeThickness = 1,
                Visibility = Visibility.Hidden
            };
            //Canvas.SetLeft(selectionRect, 0);
            //Canvas.SetTop(selectionRect, 0);
            canCompo.Children.Add(selectionRect);


            // Déplacement
            canCompo.MouseLeftButtonDown += (s, e) =>
            {
                canCompo.CaptureMouse();
                selectionRect.Visibility = Visibility.Visible; // afficher contour
            };

            canCompo.MouseLeftButtonUp += (s, e) =>
            {
                canCompo.ReleaseMouseCapture();
                selectionRect.Visibility = Visibility.Hidden; // cacher contour
            };

            canCompo.MouseMove += (s, e) =>
            {
                if (canCompo.IsMouseCaptured)
                {
                    Point pos = e.GetPosition((Canvas)canCompo.Parent);
                    Canvas.SetLeft(canCompo, pos.X - canCompo.Width / 2);
                    Canvas.SetTop(canCompo, pos.Y - canCompo.Height / 2);
                }
            };

            // Zoom et rotation
            canCompo.MouseWheel += (s, e) =>
            {
                if (Keyboard.IsKeyDown(Key.R++++++++++++++++++++) || Keyboard.IsKeyDown(Key.RightCtrl))
                {
                    rt.Angle += (e.Delta > 0) ? 90 : -90;
                }
                else
                {
                    double factor = (e.Delta > 0) ? 1.1 : 0.9;
                    st.ScaleX *= factor;
                    st.ScaleY *= factor;
                }
            };

            return canCompo;
        }
    }
   

}

