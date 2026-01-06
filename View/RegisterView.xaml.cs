using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Abdoul_Ibrahima_Josue_UA2.Data;
using Abdoul_Ibrahima_Josue_UA2.Model;

namespace Abdoul_Ibrahima_Josue_UA2.View
{
    public partial class RegisterView : UserControl
    {
        public RegisterView()
        {
            InitializeComponent();
        }

        private void CreerCompte_Click(object sender, RoutedEventArgs e)
        {
            Msg.Text = "";
            Msg.Foreground = Brushes.Red;

            string nomComplet = (NomCompletBox.Text ?? string.Empty).Trim();
            string email = (EmailBox.Text ?? string.Empty).Trim();
            string login = (LoginBox.Text ?? string.Empty).Trim();
            string mdp = (MdpBox.Password ?? string.Empty).Trim();
            string confirm = (ConfirmMdpBox.Password ?? string.Empty).Trim();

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
                    var existe = db.Utilisateurs.FirstOrDefault(u => u.NomUtilisateur == login);
                    if (existe != null)
                    {
                        Msg.Text = "Ce nom d'utilisateur existe déjà.";
                        return;
                    }

                    var user = new Utilisateur
                    {
                        NomComplet = nomComplet,
                        Email = email,
                        NomUtilisateur = login,
                        MotDePasse = mdp
                    };

                    db.Utilisateurs.Add(user);
                    db.SaveChanges();
                }

                Msg.Foreground = Brushes.Green;
                Msg.Text = "Compte créé avec succès ! Tu peux te connecter.";
            }
            catch (Exception ex)
            {
                Msg.Text = "Erreur : " + ex.Message;
            }
        }

        private void Retour_Click(object sender, RoutedEventArgs e)
        {
            var fenetre = Application.Current.MainWindow;
            if (fenetre != null)
            {
                fenetre.Content = new LoginView();
            }
        }
    }
}
