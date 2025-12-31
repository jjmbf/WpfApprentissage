using System;
using System.Data;
using System.Globalization;
using System.Numerics;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfApprentissage.Utils.Connexions;
using WpfApprentissage.Utils.Data;
using WpfApprentissage.Utils.MtdDtm;
using WpfApprentissage.Utils.Regles;
using Vector = System.Numerics.Vector;

namespace WpfApprentissage
{
    /// <summary>
    /// Logique d'interaction pour Edition.xaml
    /// </summary>
    public partial class Edition : Window
    {

        private static Point panStart;
        private static bool isPanning = false;
        public static double Zoom = 1;
        public static double Rotation = 0;
        public static int nbpH = 4;
        public static int nbpV = 4;
        public static double wPlanche { get; set; }
        public static double hPlanche { get; set; }
        public static int indexX { get; set; }
        public static int indexY { get; set; }
        public static int coor8X { get; set; }

        public static double nbNumeH = nbpH * 22;
        public static double nbNumeV = nbpV * 22;

        public static double pash = 30.10 * Zoom; // Edition.wPlanche / nbNumeH - 0.3;
        public static double pasv = 30.50 * Zoom; // Edition.hPlanche / nbNumeV - 0.3;

        public static List<TextBlock> lGraduationsH = new List<TextBlock>();
        public static List<TextBlock> lGraduationsV = new List<TextBlock>();

        public Edition()
        {
            InitializeComponent();

            IniPlanche(nbpH, nbpV);
            AjoutSymbolesExemple();
        }
        public void AjoutSymbolesExemple()
        {
            Canvas symbole1 = SymboleFactory.CreateSymbole(GraphicsTexte.GraphicTexte1);
            canPlanche.Children.Add(symbole1);
            Panel.SetZIndex(symbole1, 5);
            Canvas.SetLeft(symbole1, Conversion.mtd(double.Parse("20", CultureInfo.InvariantCulture)));
            Canvas.SetTop(symbole1, Conversion.mtd(double.Parse("20", CultureInfo.InvariantCulture)));

            Canvas symbole2 = SymboleFactory.CreateSymbole(GraphicsTexte.GraphicTexte2);
            canPlanche.Children.Add(symbole2);
            Panel.SetZIndex(symbole2, 5);
            Canvas.SetLeft(symbole2, Conversion.mtd(double.Parse("20", CultureInfo.InvariantCulture)));
            Canvas.SetTop(symbole2, Conversion.mtd(double.Parse("50", CultureInfo.InvariantCulture)));

            Canvas symbole3 = SymboleFactory.CreateSymbole(GraphicsTexte.GraphicTexte3);
            canPlanche.Children.Add(symbole3);
            Panel.SetZIndex(symbole3, 5);
            Canvas.SetLeft(symbole3, Conversion.mtd(double.Parse("20", CultureInfo.InvariantCulture)));
            Canvas.SetTop(symbole3, Conversion.mtd(double.Parse("50", CultureInfo.InvariantCulture)));

            Canvas symbole4 = SymboleFactory.CreateSymbole(GraphicsTexte.GraphicTexte4);
            canPlanche.Children.Add(symbole4);
            Panel.SetZIndex(symbole4, 5);
            Canvas.SetLeft(symbole4, Conversion.mtd(double.Parse("20", CultureInfo.InvariantCulture)));
            Canvas.SetTop(symbole4, Conversion.mtd(double.Parse("50", CultureInfo.InvariantCulture)));

            Canvas symbole5 = SymboleFactory.CreateSymbole(GraphicsTexte.GraphicTexte5);
            canPlanche.Children.Add(symbole5);
            Panel.SetZIndex(symbole5, 5);
            Canvas.SetLeft(symbole5, Conversion.mtd(double.Parse("20", CultureInfo.InvariantCulture)));
            Canvas.SetTop(symbole5, Conversion.mtd(double.Parse("50", CultureInfo.InvariantCulture)));

            
        }
        //
        public void IniPlanche(int nbpH, int nbpV)
        {
            //Platine dimensions en Dip
            double largeur = Conversion.mtd(176);   
            double hauteur = largeur ;
            // Planche dimensions en Dip
            Edition.wPlanche = nbpH * largeur;
            Edition.hPlanche = nbpV * hauteur;        
            // Nombre de numerotation Horizontales/Verticales
            Edition.nbNumeH = nbpH * 22;
            Edition.nbNumeV = nbpV * 22;
            // 
            Edition.pash = 30.21 * Zoom; 
            Edition.pasv = 30.21 * Zoom; 

            // Offset X/Y pour positionner chaque Platine
            double Xp = 0;
            double Yp = 0;

            // Boucles pour créer les Platines dans la Planche
            for (int i = 0; i < nbpV; i++)
            {
                Yp = i * hauteur +30;  // Offset Y
                Xp = 0;
                for (int j = 0; j < nbpH; j++)
                {
                    Xp = j * largeur+30;   // Offset X
                    GraphicConnexions GC = new GraphicConnexions(canPlanche, Xp, Yp, nbpH, nbpV);
                    GC.IniConnexions(canPlanche, Xp, Yp);
                }
            }
        }
        // Retour à la page Acceuil
        private void RetAcceuil(object sender, RoutedEventArgs e)
        {
            this.Owner.Show();  // réaffiche Accueil
            this.Close();
        }
        public void AjoutImage(object sender, MouseButtonEventArgs e)
        { }
        public void AjoutTexte(object sender, MouseButtonEventArgs e)
        { }
        public void AjouterTexte(object sender, MouseButtonEventArgs e)
        { }
        private void canPlanche_Rotate(object sender, MouseWheelEventArgs e)
        {    // Si Maj est enfoncé ou 'R' → Rotation de la planche
            if (Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift) || Keyboard.IsKeyDown(Key.R))
            {
                Rotation += 90;

                var rotateTransform = new RotateTransform(Rotation);


                e.Handled = true;
                // Empêche les composants de recevoir l’événement return;
                MajtxtRotation();
            }
            else
            {
                // Sinon → laisser les composants gérer la molette
                e.Handled = false;
            }
        }

        private void canPlanche_MouseWheel(object sender, MouseWheelEventArgs e)
        {    // Si Maj est enfoncé → Zoom de la planche
         if (Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift)) 
            {
                if (e.Delta > 0)
                    Zoom = Zoom + 0.1;
                else
                    Zoom = Zoom - 0.1;

                IniZoom();
                e.Handled = true;
                // Empêche les composants de recevoir l’événement return;
            } 
         // Sinon → laisser les composants gérer la molette
            e.Handled = false;
        }
        private void Window_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift))
            {
                if (e.Delta > 0)
                Zoom = Zoom + 0.1;
                else
                Zoom = Zoom - 0.1;

                e.Handled = true;
                //zoom = Math.Max(0.2, Math.Min(zoom, 5)); // limites
                IniZoom();
            }
            // Sinon → laisser les composants gérer la molette
            e.Handled = false;

        }
        // Début span
        private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.MiddleButton == MouseButtonState.Pressed || e.LeftButton == MouseButtonState.Pressed)
            {
                isPanning = true;
                panStart = e.GetPosition(this);
            }
        }

        private void Grid_MouseMove(object sender, MouseEventArgs e)
        {
            // Récupérer la position relative au Canvas
            Point pos = e.GetPosition(canPlanche);
                if (isPanning)
                {
                    Cursor = Cursors.Hand;
                    Point current = e.GetPosition(this);
                    System.Windows.Vector delta = current - panStart;

                    panTransform.X += delta.X;
                    panTransform.Y += delta.Y;

                    panStart = current;
                }
            IniRegle();
            MajtxtCoors(pos);
        }
        private void Grid_MouseUp(object sender, MouseButtonEventArgs e)
        {
            isPanning = false;
            Cursor = Cursors.Arrow;
        }
        // Bouton ZoomPlus
        private void ZoomPlus(object sender, RoutedEventArgs e)
        {
            Zoom = Zoom + 0.1;
            IniZoom();
           // var rotateTransform = new RotateTransform(90);
            canPlanche.RenderTransform = rotateTransform;
        }
      
        // Bouton ZoomMoins
        private void ZoomMoins(object sender, RoutedEventArgs e)
        {
            Zoom = Zoom - 0.1;
            IniZoom();
        }
        private void IniZoom()
            {
                zoomTransform.ScaleX = Zoom;
                zoomTransform.ScaleY = Zoom;
                pash = 30.21 * Zoom;
                pasv = 30.21 * Zoom;
                IniRegle();
                MajtxtZoom();
            }
        // Mise à jour de txtZoom
        private void MajtxtZoom()
        {
            txtZoom.Text = $"Zoom: {Zoom:P0}";
        }
        // Mise à jour de txtRotation
        private void MajtxtRotation()
        {
            txtRotation.Text = $"Rotation: {Rotation}";
        }
        // Mise à jour de txtCoors
        private void MajtxtCoors(Point pos)
        {
            Point pulz =ConvertCoor8(wPlanche,  pos);

            pulz.X = Conversion.dtm(pulz.X);
            pulz.Y = Conversion.dtm(pulz.Y);


            txtCoors.Text = $" COORDONNEES  X: {pulz.X:F0},  Y: {pulz.Y:F0}";
        }
        public void IniIndexRegle(int indexX)
        {
            if (lGraduationsH.Count == 0)
                return;
            TextBlock lab = lGraduationsH[indexX+1];
           lab.Background = Brushes.Yellow;
        }

        public static Point ConvertCoor8(double wPlanche  , Point pos)
        {
            ;
            //double p = wPlanche / (Edition.nbpH * 22);
            double vh = pos.X / pash *3.8;
            double wh = Math.Round(vh);
            double vv = pos.Y / pasv * 3.8;
            double wv = Math.Round(vv);
            Point w = new Point(wh, wv);

            return w; // Position en dehors de la plage

        }
        public void IniRegle()
        {
            Point posPlanche = canPlanche.TranslatePoint(new Point(0, 0), this); // this = Window
            
            double xcan = posPlanche.X + 30;
            double ycan = posPlanche.Y +30;
            Canvas.SetLeft(canPlanche, xcan);
            Canvas.SetTop(canPlanche, ycan);
            
           

            // Regle Horizontale
            Canvas.SetLeft(canRegleH, (double)posPlanche.X);
            Canvas.SetTop(canRegleH, 0);
            canRegleH.Width = Edition.wPlanche;
            double posh=20;
            canRegleH.Children.Clear();
            lGraduationsH.Clear();

            for (int i = 1; i <= nbNumeH; i++)
            {
                string label = $"{i:00}";

                TextBlock lab = new TextBlock
                {
                    Text = label,
                    FontSize = 12,
                    FontWeight = FontWeights.Bold,
                };

                lGraduationsH.Add(lab);

                posh = Math.Round(pash * i, 3);   
                posh -= 20;
                posh = Math.Abs(posh);
                Canvas.SetLeft(lab, posh);
                Canvas.SetTop(lab, 3);
                canRegleH.Children.Add(lab);
            }
            
            // Regle Verticale
            Canvas.SetLeft(canRegleV, 0);
            Canvas.SetTop(canRegleV, (double)posPlanche.Y );
            canRegleV.Height = Edition.hPlanche;
            double posv = 20;
            canRegleV.Children.Clear();
            lGraduationsV.Clear();


            for (int i = 1; i <= nbNumeV; i++)
            {
                string label = $"{i:00}";

                TextBlock lab = new TextBlock
                {
                    Text = label,
                    FontSize = 12,
                    FontWeight = FontWeights.Bold,
                };
                lGraduationsV.Add(lab);

                posv = Math.Round(pasv * i, 3);
                posv -= 20;
                posv = Math.Abs(posv);
                Canvas.SetLeft(lab, 2);
                Canvas.SetTop(lab, posv);
                canRegleV.Children.Add(lab);

            }
            
        }
    }
}
