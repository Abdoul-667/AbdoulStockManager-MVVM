using System.Linq;
using System.Windows;
using Abdoul_Ibrahima_Josue_UA2.Data;
using Abdoul_Ibrahima_Josue_UA2.Model; 

namespace Abdoul_Ibrahima_Josue_UA2
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void CreerCompte_Click(object sender, RoutedEventArgs e)
        {
            Msg.Text = "";

            string nom = NomBox.Text.Trim();
            string prenom = PrenomBox.Text.Trim();
            string email = EmailBox.Text.Trim();
            string login = LoginBox.Text.Trim();
            string mdp = MdpBox.Password.Trim();
            string confirm = ConfirmMdpBox.Password.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(mdp))
            {
                Msg.Text = "Nom d'utilisateur et mot de passe sont obligatoires.";
                return;
            }

            if (mdp != confirm)
            {
                Msg.Text = "Les mots de passe ne correspondent pas.";
                return;
            }

            try
            {
                using (var db = new AppDbContext())
                {
                    // Vérifier si le login existe déjà
                    var existe = db.Utilisateurs.FirstOrDefault(u => u.NomUtilisateur == login);
                    if (existe != null)
                    {
                        Msg.Text = "Ce nom d'utilisateur existe déjà.";
                        return;
                    }

                    var user = new Utilisateur
                    {
                        NomUtilisateur = login,
                        MotDePasse = mdp
                    };

                    db.Utilisateurs.Add(user);
                    db.SaveChanges();
                }

                MessageBox.Show("Compte créé avec succès !", "Succès",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            catch (System.Exception ex)
            {
                string inner = ex.InnerException != null ? ex.InnerException.Message : "";
                Msg.Text = "Erreur détaillée : " + ex.Message + "\n" + inner;
            }

        }

        private void Annuler_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
