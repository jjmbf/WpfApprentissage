using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using WpfApprentissage.Utils.Regles;


namespace WpfApprentissage
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
       

        public static Rectangle selectionRect = new();

        public Canvas canPlanche { get; private set; }

        //private Canvas canPlanche;
        //private RegleDrawer regles = new RegleDrawer();

        public MainWindow()
        {
            InitializeComponent();
           

        }
        // Appel Fenetres Annexes
        private void ClickFenSymbole(object sender, RoutedEventArgs e)
        {
            Symbole Fen = new Symbole();
            Fen.Owner = this;   // Accueil devient le parent
            Fen.Show();

            this.Hide();            // Accueil reste en mémoire, mais invisible

        }

        private void ClickFenEdition(object sender, RoutedEventArgs e)
        {
            Edition Fen = new Edition();
            Fen.Owner = this;   // Accueil devient le parent
            Fen.Show();

            this.Hide();            // Accueil reste en mémoire, mais invisible

        }









   
}
}

















































































































































































































































































































