using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Abdoul_Ibrahima_Josue_UA2.Data;
using Abdoul_Ibrahima_Josue_UA2.Model;

namespace Abdoul_Ibrahima_Josue_UA2.View.Produits
{
    public partial class ModifierProduitView : UserControl
    {
        private Produit produitSelectionne; // pas de '?'

        public ModifierProduitView()
        {
            InitializeComponent();  // ⚠️ très important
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

        private void ProduitsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            produitSelectionne = ProduitsGrid.SelectedItem as Produit;
            if (produitSelectionne != null)
            {
                NomBox.Text = produitSelectionne.Nom;
                DescBox.Text = produitSelectionne.Description;
                PrixBox.Text = produitSelectionne.Prix.ToString();
                Msg.Text = "";
            }
        }

        private void Enregistrer_Click(object sender, RoutedEventArgs e)
        {
            Msg.Text = "";

            if (produitSelectionne == null)
            {
                Msg.Text = "Sélectionne d'abord un produit.";
                Msg.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            if (!double.TryParse(PrixBox.Text, out double prix))
            {
                Msg.Text = "Prix invalide.";
                Msg.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            try
            {
                using (var db = new AppDbContext())
                {
                    var p = db.Produits.FirstOrDefault(x => x.Id == produitSelectionne.Id);
                    if (p != null)
                    {
                        p.Nom = NomBox.Text;
                        p.Description = DescBox.Text;
                        p.Prix = prix;
                        db.SaveChanges();
                    }
                }

                Msg.Text = "Produit modifié.";
                Msg.Foreground = System.Windows.Media.Brushes.Green;
                ChargerProduits();
            }
            catch (System.Exception ex)
            {
                Msg.Text = "Erreur : " + ex.Message;
                Msg.Foreground = System.Windows.Media.Brushes.Red;
            }
        }
    }
}
