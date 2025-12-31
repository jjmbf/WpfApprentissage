using System.Globalization;
using System.Windows;
using System.Windows.Media;
using WpfApprentissage.Couleurs;
using WpfApprentissage.Utils.MtdDtm;

namespace WpfApprentissage.Utils.Dessins
{
    public static class Dessin
    {
       

        public static System.Windows.Shapes.Path LineH(double x, double y, double l, double e, double c)
        {
            double X = Conversion.mtd(x);
            double Y = Conversion.mtd(y);
            double L = Conversion.mtd(l);
            double E = Conversion.mtd(e);
            int C = (int)c;

            LineGeometry myLine = new()
            {
                StartPoint = new Point(X, Y),
                EndPoint = new Point(X + L, Y)
            };

            Brush brushC = Couleur.IniBrush(C);

            System.Windows.Shapes.Path p = new()
            {
                Stroke = brushC,
                StrokeThickness = E,
                Data = myLine
            };
            return p;
        }
        public static System.Windows.Shapes.Path LineV(double x, double y, double l, double e, double c)
        {
            double X = Conversion.mtd(x);
            double Y = Conversion.mtd(y);
            double L = Conversion.mtd(l);
            double E = Conversion.mtd(e);
            int C = (int)c;

            LineGeometry myLine = new()
            {
                StartPoint = new Point(X, Y),
                EndPoint = new Point(X, Y + L)
            };

            Brush brushC =Couleur.IniBrush(C);

            System.Windows.Shapes.Path p = new()
            {
                Stroke = brushC,
                //Fill = brushC,
                StrokeThickness = E,
                Data = myLine
            };
            return p;
        }
        public static System.Windows.Shapes.Path PastilleRonde(double x, double y, double r, double e, double c, double f)
        {
            double X = Conversion.mtd(x);
            double Y = Conversion.mtd(y);
            double R = Conversion.mtd(r);
            double E = Conversion.mtd(e);

            int C = (int)c;
            int F = (int)f;

            EllipseGeometry myPastille = new()
            {
                Center = new Point(X, Y),
                RadiusX = R,
                RadiusY = R
            };
            Brush brushC = Couleur.IniBrush(C);
            Brush brushF = Couleur.IniBrush(F);

            System.Windows.Shapes.Path p = new()
            {
                Fill = brushF,
                Stroke = brushC,

                StrokeThickness = E,
                Data = myPastille
            };
            return p;
        }
        public static System.Windows.Shapes.Path Rect(double x, double y, double w, double h, double r, double e, double c, double f)
        {
            //double x = double.Parse(xStr, CultureInfo.InvariantCulture);
            double X = Conversion.mtd(x);
            double Y = Conversion.mtd(y);
            double W = Conversion.mtd(w);
            double H = Conversion.mtd(h);
            double R = Conversion.mtd(r);
            double E = Conversion.mtd(e);
            int C = (int)c;
            int F = (int)f;

            RectangleGeometry myRect = new()
            {
                Rect = new Rect(X, Y, W, H),
                RadiusX = R,
                RadiusY = R
            };

            Brush brushC = Couleur.IniBrush(C);
            Brush brushF = Couleur.IniBrush(F);

            System.Windows.Shapes.Path p = new()
            {
                Stroke = brushC,
                Fill = brushF,
                StrokeThickness = E,
                Data = myRect
            };
            return p;
        }
        public static System.Windows.Shapes.Path RectS(double x, double y, double w, double h, double r, double e, double c, double f)
        {
            //double x = double.Parse(xStr, CultureInfo.InvariantCulture);
            double X = Conversion.mtd(x);
            double Y = Conversion.mtd(y);
            double W = Conversion.mtd(w);
            double H = Conversion.mtd(h);
            double R = Conversion.mtd(r);
            double E = Conversion.mtd(e);
            int C = (int)c;
            int F = (int)f;

            RectangleGeometry myRect = new()
            {
                Rect = new Rect(X, Y, W, H),
                RadiusX = R,
                RadiusY = R
            };

            Brush brushC = Couleur.IniBrush(C);
            Brush brushF = Couleur.IniBrush(F);

            System.Windows.Shapes.Path path = new()
            {
                Stroke = brushC,
                Fill = brushF,
                StrokeThickness = 1,
                Data = myRect
            };
            System.Windows.Shapes.Path p = path;
            return p;
        }
        public static System.Windows.Shapes.Path LineA(double x, double y, double l, double e, double a, double c)
        {
            double X = Conversion.mtd(x);
            double Y = Conversion.mtd(y);
            double L = Conversion.mtd(l);
            double E = Conversion.mtd(e);

            int C = (int)c;

            // Conversion angle en radians
            double ar = a * Math.PI / 180.0;

            // Calcul du point d’arrivée
            double Xf = X + L * Math.Cos(ar);
            double Yf = Y + L * Math.Sin(ar);

            // Création de la ligne
            LineGeometry myLine = new()
            {
                StartPoint = new Point(X, Y),
                EndPoint = new Point(Xf, Yf)
            };
            Brush brushC = Couleur.IniBrush(C);

            System.Windows.Shapes.Path p = new()
            {
                Stroke = brushC,
                StrokeThickness = E,
                Data = myLine
            };
            return p;
        }
        public static System.Windows.Shapes.Path POlY(double x, double y, double x1, double y1, double x2, double y2, double e, double c, double f)
        {
            double X = Conversion.mtd(x);
            double Y = Conversion.mtd(y);
            double X1 = Conversion.mtd(x1);
            double Y1 = Conversion.mtd(y1);
            double X2 = Conversion.mtd(x2);
            double Y2 = Conversion.mtd(y2);
            double E = Conversion.mtd(e);

            int C = (int)c;
            int F = (int)f;

            string triangle = string.Format(CultureInfo.InvariantCulture,
            "M {0} {1} L {2} {3} L {4} {5} Z",
            X, Y, X1, Y1, X2, Y2);

            Brush brushC = Couleur.IniBrush(C);
            Brush brushF = Couleur.IniBrush(F);

            System.Windows.Shapes.Path p = new()
            {
                Stroke = brushC,
                Fill = brushF,
                StrokeThickness = e,
                Data = Geometry.Parse(triangle)
            };
            return p;
        }
        public static System.Windows.Shapes.Path SP(double x, double y, double x1, double y1, double x2, double y2, double e, double c, double f)
        {
            double X = Conversion.mtd(x);
            double Y = Conversion.mtd(y);
            double X1 = Conversion.mtd(x1);
            double Y1 = Conversion.mtd(y1);
            double X2 = Conversion.mtd(x2);
            double Y2 = Conversion.mtd(y2);
            double E = Conversion.mtd(e);

            int C = (int)c;
            int F = (int)f;

            Spline spline = new Spline(X, Y, X1, Y1, X2, Y2);
            Brush brushC = Couleur.IniBrush(C);
            Brush brushF = Couleur.IniBrush(F);

            System.Windows.Shapes.Path p = new()
            {
                Stroke = brushC,
                StrokeThickness = e,
                Data = spline.geom
            };
            return p;
        }
        public static VisualHost TC(double x, double y, double x1, double y1, double pos, double r, double e, double c, double f, double a)
        {
            double X = Conversion.mtd(x);
            double Y = Conversion.mtd(y);
            double X1 = Conversion.mtd(x1);
            double Y1 = Conversion.mtd(y1);
            double R = Conversion.mtd(r);

            double E = Conversion.mtd(e);

            int C = (int)c;
            int F = (int)f;

            Brush brushC = Couleur.IniBrush(C);
            Brush brushF = Couleur.IniBrush(F);

            EllipseGeometry circle = new EllipseGeometry(new Point(X, Y), R,R);
            PathGeometry pathGeometry = circle.GetOutlinedPathGeometry();

            FormattedText formattedText = new FormattedText(
                "tx",
                CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                new Typeface(
                new FontFamily("Arial"),
                FontStyles.Normal,
                FontWeights.Bold,      // ← GRAS
                FontStretches.Normal),
                16,
                Brushes.Black,
                1.0
                );

            Geometry textGeometry = formattedText.BuildGeometry(new Point(x, y));

            DrawingVisual visual = new();
            using DrawingContext dc = visual.RenderOpen();
            double angleStep = a / formattedText.Text.Length;
            //double radius = 100;
            Point center = new Point(x, y);

            for (int i = 0; i < formattedText.Text.Length; i++)
            {
                char T = formattedText.Text[i];
                FormattedText ftChar = new FormattedText(
                    T.ToString(),
                    CultureInfo.CurrentCulture,
                    FlowDirection.LeftToRight,
                    new Typeface(
                    new FontFamily("Arial"),
                    FontStyles.Normal,
                    FontWeights.Bold,      // ← GRAS
                    FontStretches.Normal),
                    18,                         //size of each character
                    Brushes.Black,
                    1.0);

                double angle = (i + pos) * angleStep * Math.PI / 180;     // Convert to radians
                x = center.X + R * Math.Cos(angle);
                y = center.Y + R * Math.Sin(angle);

                dc.PushTransform(new RotateTransform(angle * 180 / Math.PI + 90, x, y));
                dc.DrawText(ftChar, new Point(x, y));
                dc.Pop();
            }

            VisualHost host = new VisualHost(visual);
            return host;


        }
    }
    public class VisualHost : FrameworkElement
    {
        private Visual _visual;
        public VisualHost(Visual visual) => _visual = visual;
        protected override Visual GetVisualChild(int index) => _visual;
        protected override int VisualChildrenCount => 1;
    }
    public class Spline
    {
        public readonly PathFigure fig = new PathFigure();
        public PathGeometry geom = new PathGeometry();

        public Spline(double x, double y, double x2, double y2, double x3, double y3)
        {
            fig.StartPoint = new Point(x, y);
            fig.Segments.Add(new BezierSegment(

            new Point(x, y),
            new Point(x2, y2),
            new Point(x3, y3),
            true));

            geom.Figures.Add(fig);


        }
        //PathFigure fig = new PathFigure();
        //fig.StartPoint = new Point(50, 100);
        //fig.Segments.Add(new BezierSegment(
        //        new Point(100, 20),
        //        new Point(200, 180),
        //        new Point(300, 100),
        //        true));

        //    PathGeometry geom = new PathGeometry();
        //geom.Figures.Add(fig);
        //    Path path = new Path
        //    {
        //        Stroke = Brushes.Red,
        //        StrokeThickness = 10,
        //        Data = geom
        //    };



    }

}

