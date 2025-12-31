using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WpfApprentissage.Utils.Regles
{
    //internal class RegleDrawer
        
    //{
    //    public Canvas CanPlanche { get; set; }
    //    public Canvas CanRegleH { get; set; }
    //    public Canvas CanRegleV { get; set; }
    //    public double Zoom { get; set; } = 1.0;

    //    public double Unite { get; set; } = 20.0; // 10 mm ou 10 px selon ton système
    //    public object txtCoors { get; private set; }

    //    public RegleDrawer(Canvas canPlanche, Canvas canRegleH, Canvas canRegleV, double Zoom)
    //    {
    //        CanPlanche = canPlanche;
    //        CanRegleH = canRegleH;
    //        CanPlanche = canRegleV;
    //        this.Zoom = Zoom;
    //    }
        //public void Update()
        //{
        //    if (CanPlanche == null || CanRegleH == null || CanRegleV == null)
        //        return;

        //    // Effacer les anciennes règles
        //    CanRegleH.Children.Clear();
        //    CanRegleV.Children.Clear();

        //    // Récupérer dimensions réelles
        //    double w = CanPlanche.ActualWidth;
        //    double h = CanPlanche.ActualHeight;

        //    // Pas réel en pixels
        //    double pas = Unite * Zoom;

        //    // --- RÈGLE HORIZONTALE ---
        //    for (int i = 0; i * pas <= w; i++)
        //    {
        //        double x = Math.Round(i * pas, 3);

        //        // Trait
        //        Line l = new Line
        //        {
        //            X1 = x,
        //            Y1 = 0,
        //            X2 = x,
        //            Y2 = (i % 8 == 0) ? 12 : 0,
        //            Stroke = Brushes.Black,
        //            StrokeThickness = 1
        //        };
        //        CanRegleH.Children.Add(l);

        //        // Numéro toutes les 10 unités
        //        if (i % 8 == 0)
        //        {
        //            string txt = $"{i:00}";

        //            var ft = new FormattedText
        //            (
        //                txt,
        //                CultureInfo.InvariantCulture,
        //                FlowDirection.LeftToRight,
        //                new Typeface("Segoe UI"),
        //                10,
        //                Brushes.Black,
        //                1.0
        //            );

        //            double wtxt = ft.Width;

        //            DrawingVisual dv = new DrawingVisual();
        //            using (DrawingContext dc = dv.RenderOpen())
        //            {
        //                dc.DrawText(ft, new Point(x - wtxt / 2, 1));
        //            }

        //            // Convertir en Image pour Canvas
        //            RenderTargetBitmap bmp = new RenderTargetBitmap(
        //                (int)Math.Ceiling(ft.Width),
        //                (int)Math.Ceiling(ft.Height),
        //                96, 96,
        //                PixelFormats.Pbgra32
        //            );
        //            bmp.Render(dv);

        //            Image img = new Image { Source = bmp };
        //            Canvas.SetLeft(img, x - wtxt / 2);
        //            Canvas.SetTop(img, 1);
        //            CanRegleH.Children.Add(img);
        //        }
        //    }

        //    // --- RÈGLE VERTICALE ---
        //    for (int i = 0; i * pas <= h; i++)
        //    {
        //        double y = Math.Round(i * pas, 3);

        //        Line l = new Line
        //        {
        //            X1 = 0,
        //            Y1 = y,
        //            X2 = (i % 10 == 0) ? 12 : 6,
        //            Y2 = y,
        //            Stroke = Brushes.Black,
        //            StrokeThickness = 1
        //        };
        //        CanRegleV.Children.Add(l);

        //        if (i % 8 == 0)
        //        {
        //            string txt = $"{i:00}";

        //            var ft = new FormattedText(
        //                txt,
        //                CultureInfo.InvariantCulture,
        //                FlowDirection.LeftToRight,
        //                new Typeface("Segoe UI"),
        //                10,
        //                Brushes.Black,
        //                1.0
        //            );

        //            double htxt = ft.Height;

        //            DrawingVisual dv = new DrawingVisual();
        //            using (DrawingContext dc = dv.RenderOpen())
        //            {
        //                dc.DrawText(ft, new Point(3, y - htxt / 2));
        //            }

        //            RenderTargetBitmap bmp = new RenderTargetBitmap(
        //                (int)Math.Ceiling(ft.Width),
        //                (int)Math.Ceiling(ft.Height),
        //                96, 96,
        //                PixelFormats.Pbgra32
        //            );
        //            bmp.Render(dv);

        //            Image img = new Image { Source = bmp };
        //            Canvas.SetLeft(img, 3);
        //            Canvas.SetTop(img, y - htxt / 2);
        //            CanRegleV.Children.Add(img);
        //        }
        //    }
        //}
        //public void IniRegle()
        //{
        //    // Correction : le deuxième argument doit être un UIElement (typiquement le parent du Canvas)
        //    // Ici, on suppose que CanPlanche.Parent est bien un UIElement
        //    UIElement parent = CanPlanche.Parent as UIElement;
        //    Point posPlanche = parent != null
        //        ? CanPlanche.TranslatePoint(new Point(0, 0), parent)
        //        : new Point(0, 0);

        //    double xcan = posPlanche.X;
        //    double ycan = posPlanche.Y;
        //    double wPlanche = CanPlanche.ActualWidth * Zoom;
        //    double hPlanche = CanPlanche.ActualHeight * Zoom;
        //    txtCoors.Text = $" COORDONNEES  X: {xcan:F1} mm,  Y: {ycan:F1} mm";
        //    Canvas.SetLeft(CanRegleH, xcan);
        //    Canvas.SetTop(CanRegleH, 0);
        //    CanRegleH.Width = wPlanche;

        //    Canvas.SetLeft(CanRegleV, 0);
        //    Canvas.SetTop(CanRegleV, ycan);
        //    CanRegleV.Height = hPlanche;

        //    int nbNumeH = 88;
        //    double pash = wPlanche / nbNumeH - 0.3;
        //    double dpash = 4;
        //    double pash2 = pash;
        //    double posh;
        //    CanRegleH.Children.Clear();

        //    for (int i = 1; i <= nbNumeH; i++)
        //    {
        //        string label = $"{i:00}";

        //        TextBlock lab = new TextBlock
        //        {
        //            Text = label,
        //            FontSize = 12,
        //            FontWeight = FontWeights.Bold,
        //        };
        //        double wtxt = 19;
        //        posh = Math.Round(((pash * i) - wtxt / 2) * Zoom, 3);

        //        if (i == 1)
        //            posh = dpash;

        //        Canvas.SetLeft(lab, posh);
        //        Canvas.SetTop(lab, 3);
        //        CanRegleH.Children.Add(lab);
        //    }
        //}

    }



