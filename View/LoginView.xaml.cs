using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Abdoul_Ibrahima_Josue_UA2.Data;

namespace Abdoul_Ibrahima_Josue_UA2.View
{
    public partial class LoginView : UserControl
    {
        public LoginView()
        {
            InitializeComponent();
        }

        private void SeConnecterBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageErreur.Text = "";

            string nomSaisi = (NomUtilisateurBox.Text ?? string.Empty).Trim();
            string mdpSaisi = (MotDePasseBox.Password ?? string.Empty).Trim();

            // ⚠️ si l'utilisateur n'a rien tapé
            if (string.IsNullOrEmpty(nomSaisi) || string.IsNullOrEmpty(mdpSaisi))
            {
                MessageErreur.Text = "Entre ton nom d'utilisateur et ton mot de passe.";
                return;
            }

            try
            {
                using (var db = new AppDbContext())
                {
                    // 1️⃣ On cherche dans la base les comptes créés
                    var user = db.Utilisateurs
                                 .FirstOrDefault(u =>
                                     (u.NomUtilisateur ?? "").Trim() == nomSaisi &&
                                     (u.MotDePasse ?? "").Trim() == mdpSaisi);

                    if (user != null)
                    {
                        // ✅ Utilisateur trouvé en base → connexion OK
                        AllerVersMainView();
                        return;
                    }
                }

                // 2️⃣ Fallback : admin / 1234 marche toujours même s'il n'est pas en base
                if (nomSaisi == "admin" && mdpSaisi == "1234")
                {
                    AllerVersMainView();
                }
                else
                {
                    MessageErreur.Text = "Identifiants incorrects";
                }
            }
            catch (System.Exception ex)
            {
                MessageErreur.Text = "Erreur base : " + ex.Message;
            }
        }

        private void AllerVersMainView()
        {
            var fenetre = Application.Current.MainWindow;
            if (fenetre != null)
            {
                fenetre.Content = new MainView();
            }
            else
            {
                MessageBox.Show("Fenêtre principale introuvable.");
            }
        }

        private void CreerCompte_Click(object sender, RoutedEventArgs e)
        {
            var fenetre = Application.Current.MainWindow;
            if (fenetre != null)
            {
                fenetre.Content = new RegisterView();
            }
        }

        private void MotPasseOublie_Click(object sender, RoutedEventArgs e)
        {
            MessageErreur.Text = "Fonction 'mot de passe oublié' non disponible. Contacte l'administrateur.";
        }
    }
}
