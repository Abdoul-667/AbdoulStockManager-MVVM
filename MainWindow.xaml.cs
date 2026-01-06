using System.Windows;
using Abdoul_Ibrahima_Josue_UA2.View;

namespace Abdoul_Ibrahima_Josue_UA2
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Au démarrage : afficher l'écran de connexion
            this.Content = new LoginView();
        }
    }
}
