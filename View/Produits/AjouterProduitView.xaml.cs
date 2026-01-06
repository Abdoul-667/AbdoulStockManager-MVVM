using System.Windows;
using System.Windows.Controls;
using Abdoul_Ibrahima_Josue_UA2.Data;
using Abdoul_Ibrahima_Josue_UA2.Model;

namespace Abdoul_Ibrahima_Josue_UA2.View.Produits
{
    public partial class AjouterProduitView : UserControl
    {
        public AjouterProduitView()
        {
            InitializeComponent();
        }

        private void Enregistrer_Click(object sender, RoutedEventArgs e)
        {
            Msg.Text = "";

            if (string.IsNullOrWhiteSpace(NomBox.Text))
            {
                Msg.Text = "Le nom est requis.";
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
                    var produit = new Produit
                    {
                        Nom = NomBox.Text,
                        Description = DescBox.Text,
                        Prix = prix
                    };
                    db.Produits.Add(produit);
                    db.SaveChanges();
                }

                Msg.Text = "Produit ajouté avec succès !";
                Msg.Foreground = System.Windows.Media.Brushes.Green;
                NomBox.Text = "";
                DescBox.Text = "";
                PrixBox.Text = "";
            }
            catch (System.Exception ex)
            {
                Msg.Text = "Erreur : " + ex.Message;
                Msg.Foreground = System.Windows.Media.Brushes.Red;
            }
        }
    }
}
