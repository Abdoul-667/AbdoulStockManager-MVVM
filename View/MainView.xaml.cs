using System.Windows;
using System.Windows.Controls;
using Abdoul_Ibrahima_Josue_UA2.View.Produits;

namespace Abdoul_Ibrahima_Josue_UA2.View
{
    public partial class MainView : UserControl
    {
        public MainView()
        {
            InitializeComponent();
            ContentArea.Content = new ListeProduitsView();
        }

        private void Tous_Click(object sender, RoutedEventArgs e)
        {
            ContentArea.Content = new ListeProduitsView();
        }

        private void Ajouter_Click(object sender, RoutedEventArgs e)
        {
            ContentArea.Content = new AjouterProduitView();
        }

        private void Modifier_Click(object sender, RoutedEventArgs e)
        {
            ContentArea.Content = new ModifierProduitView();
        }

        private void Supprimer_Click(object sender, RoutedEventArgs e)
        {
            ContentArea.Content = new SupprimerProduitView();
        }

        private void Rechercher_Click(object sender, RoutedEventArgs e)
        {
            ContentArea.Content = new RechercherProduitView();
        }
    }
}
