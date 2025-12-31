using Microsoft.VisualBasic;
using System.Windows.Controls;
using System.Windows.Media;
using WpfApprentissage.Utils.Dessins;
using WpfApprentissage.Utils.MtdDtm;

namespace WpfApprentissage.Utils.Connexions
{
    public class GraphicConnexions
    {
        public string Typ { get; }      
        public double X { get; }
        public double Y { get; }
        private double xp;
        private double yp;
        public double Xp { get; }
        public double Yp { get; }

        public System.Windows.Shapes.Path FillPath { get; set; }
        public Brush fillBrush = Brushes.Beige;

        // Affiche les Connexions d'une Platine
        public GraphicConnexions(Canvas canPlanche, double xp, double yp,int nbpH, int nbpV)
        {
            Xp = xp;    // Offset X de la Platine dans la Planche
            Yp = yp;    // Offset Y de la Platine dans la Planche
            IniConnexions(canPlanche, Xp, Yp);
            
            IniCadre(canPlanche, nbpH, nbpV);
            int nbPastH = nbpH * 22;
            int nbPastV = nbpV * 22;
            //IniPastilles(canPlanche, nbPastH, nbPastV);
        }
        
        // Affiche l'ensemble des Connexions d'une Platine
        // xp/yp: Offset X/Y de chaque Platine sur la Planche
        public void IniConnexions(Canvas can, double xp, double yp)
        {
            xp=MtdDtm.Conversion.dtm(xp);
            yp=MtdDtm.Conversion.dtm(yp);

            double X = 9+xp;
            double Y = 4.0+yp;
            IniUneConnexion("H158", X, Y, can); //1

            X = 4+xp;
            Y = 1+yp;
            IniUneConnexion("V176", X, Y, can);  //2

            X = 60 + xp;
            Y = 9.5 + yp;
            IniUneConnexion("V158", X, Y, can);     //3

            X = 116+xp;
            Y = 9+yp;
            IniUneConnexion("V158", X, Y, can);     //4

            X = 172+xp;
            Y = 1 + yp;
            IniUneConnexion("V176", X, Y, can);     //5

            X = 9 + xp;
            Y = 172.5 + yp;
            IniUneConnexion("H158", X, Y, can);     //6

            X = 9 + xp;
            Y = 12.5+yp;

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 20; j++)
                {
                    IniUneConnexion("H46", X, Y, can);
                    Y = Y + 8;
                }
                 X = X+56;
                Y = 12.5+yp;
            }
          
        }
        // Affiche une Connexion selon son Type, à la positionx,y       
        public void IniUneConnexion(string Type, double x, double y, Canvas canvas)
        {
            double E = 6.0;
            System.Windows.Shapes.Path path = new();
            double coul = 10; //Couleur Connexions
            double l;

            switch (Type)
            {
                case "V176":
                    l = 176;
                    path = Dessin.LineV(x, y, l, E, coul); // Correction des arguments
                    break;

                case "V158":
                    l = 158;
                    path = Dessin.LineV(x, y, l, E, coul);
                    break;

                case "H158":
                    l = 158;
                    path = Dessin.LineH(x, y, l, E, coul);
                    break;

                case "H46":
                    l = 46;
                    path = Dessin.LineH(x, y, l, E, coul);
                    break;

                default:
                    break;
            }
            canvas.Children.Add(path);

        }
        // Dessine un Cadre entourant chaque Platine
        public void IniCadre(Canvas canPlanche, int nbpH, int nbpV)
        {
            double x = 0;   
            double y = 0;   
            double w = 176;
            double h = w;
            double e = 0.25;
            double coul = 13;

            for (int i = 0; i < nbpH; i++)
            {
                for (int j = 0; j < nbpV; j++)
                {
                    System.Windows.Shapes.Path path = new(); 
                    path = Dessin.Rect(x, y, w,h ,0, e, coul, 12);
                    canPlanche.Children.Add(path); 
                    Canvas.SetLeft(path, 30);
                    Canvas.SetTop(path, 30);
                    Panel.SetZIndex(path, 4);
                    y = y + w;  
                                //      System.Windows.MessageBox.Show("x=" + x + " y=" + y);
                }
                x = x+ w;  
                y = 0;   

            }



        }
        //Bloquer, demande trop de ressource au-de-la de 4 Platines
        public void IniPastilles(Canvas canPlanche, int nbPastH, int nbPastV)
        {
            System.Windows.Shapes.Path path = new();

            double x = 4;   // +xp;
            double y = 4;   // +yp;
            for (int i=0; i < nbPastH; i++)
            {
                for (int j = 0; j < nbPastV; j++)
                {
                    //double x, double y, double r, double e, double c, double f
                    path = Dessin.PastilleRonde(x, y, 0.5, 1, 1, 12);
                    canPlanche.Children.Add(path);
                    Panel.SetZIndex(path, 4);
                    y = y + 8;  // + xp;
                         //      System.Windows.MessageBox.Show("x=" + x + " y=" + y);
 }
                x = x+8;  // + xp;
                y = 4;   // + yp;

            }



        }
     

    }


}

