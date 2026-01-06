using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Abdoul_Ibrahima_Josue_UA2.Data;
using Abdoul_Ibrahima_Josue_UA2.Model;

namespace Abdoul_Ibrahima_Josue_UA2.View.Produits
{
    public partial class SupprimerProduitView : UserControl
    {
        public SupprimerProduitView()
        {
            InitializeComponent();
            ChargerProduits();
        }

        private void ChargerProduits()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    ProduitsGrid.ItemsSource = db.Produits.ToList();
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void Supprimer_Click(object sender, RoutedEventArgs e)
        {
            Msg.Text = "";

            var produit = ProduitsGrid.SelectedItem as Produit;
            if (produit == null)
            {
                Msg.Text = "Sélectionne un produit.";
                Msg.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            var confirm = MessageBox.Show(
                $"Supprimer le produit '{produit.Nom}' ?",
                "Confirmation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes)
                return;

            try
            {
                using (var db = new AppDbContext())
                {
                    var p = db.Produits.FirstOrDefault(x => x.Id == produit.Id);
                    if (p != null)
                    {
                        db.Produits.Remove(p);
                        db.SaveChanges();
                    }
                }

                Msg.Text = "Produit supprimé.";
                Msg.Foreground = System.Windows.Media.Brushes.Green;
                ChargerProduits();
            }
            catch (System.Exception ex)
            {
                Msg.Text = "Erreur : " + ex.Message;
                Msg.Foreground = System.Windows.Media.Brushes.Red;
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            ChargerProduits();
        }
    }
}
