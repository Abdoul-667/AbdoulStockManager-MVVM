using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Abdoul_Ibrahima_Josue_UA2.Data;

namespace Abdoul_Ibrahima_Josue_UA2.View.Produits
{
    public partial class RechercherProduitView : UserControl
    {
        public RechercherProduitView()
        {
            InitializeComponent();
        }

        private void Rechercher_Click(object sender, RoutedEventArgs e)
        {
            Msg.Text = "";
            var terme = (RechercheBox.Text ?? string.Empty).Trim().ToLower();

            if (string.IsNullOrWhiteSpace(terme))
            {
                Msg.Text = "Tape un nom ou une partie du nom.";
                Msg.Foreground = System.Windows.Media.Brushes.Red;
                ProduitsGrid.ItemsSource = null;
                return;
            }

            try
            {
                using (var db = new AppDbContext())
                {
                    var resultats = db.Produits
                        .Where(p => (p.Nom ?? string.Empty).ToLower().Contains(terme))
                        .ToList();

                    ProduitsGrid.ItemsSource = resultats;

                    if (resultats.Count == 0)
                    {
                        Msg.Text = "Aucun produit trouvé.";
                        Msg.Foreground = System.Windows.Media.Brushes.Red;
                    }
                    else
                    {
                        Msg.Text = $"{resultats.Count} produit(s) trouvé(s).";
                        Msg.Foreground = System.Windows.Media.Brushes.Green;
                    }
                }
            }
            catch (System.Exception ex)
            {
                Msg.Text = "Erreur : " + ex.Message;
                Msg.Foreground = System.Windows.Media.Brushes.Red;
            }
        }
    }
}
