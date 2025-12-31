using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApprentissage.Utils.Connexions;

namespace WpfApprentissage.Utils.Composant
{
    //Represente un composant graphique
    public class Composant
    {
        private int id;
        private string nom;
        private double x;
        private double y;
        private int orientation;
        private List<ComposantParas> lComposantParas = [];

        public int Id
        {
            get => id;
            set => id = value;
        }
        public double X
        {
            get => (int)x;
            set => x = value;
        }
        public double Y
        {
            get => (int)y;
            set => y = value;
        }
        public int Orientation
        {
            get => (int)orientation;
            set => orientation = value;
        }


        public class ComposantParas
        {
            private string nom= "nom";
            private string valeur = "100";
            public string Nom
            {
                get => nom;
                set => nom = value;
            }
            public string Valeur
            {
                get => valeur;
                set => valeur = value;
            }
          
        }
    }
}
