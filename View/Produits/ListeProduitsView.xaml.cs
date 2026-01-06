using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Abdoul_Ibrahima_Josue_UA2.Data;

namespace Abdoul_Ibrahima_Josue_UA2.View.Produits
{
    /// <summary>
    /// Logique d'interaction pour ListeProduitsView.xaml
    /// </summary>
    public partial class ListeProduitsView : UserControl
    {
        public ListeProduitsView()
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

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            ChargerProduits();
        }
    }
}