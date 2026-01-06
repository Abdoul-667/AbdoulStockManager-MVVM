using Abdoul_Ibrahima_Josue_UA2.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows;

namespace Abdoul_Ibrahima_Josue_UA2.ViewModel
{
    public partial class LoginViewModel : ObservableObject
    {
        [ObservableProperty]
        private string nomUtilisateur;

        [ObservableProperty]
        private string motDePasse;

        [ObservableProperty]
        private string messageErreur;

        // Commande liée au bouton "Se connecter"
        public IRelayCommand LoginCommand => new RelayCommand(VerifierLogin);

        private void VerifierLogin()
        {
            try
            {
                using var db = new AppDbContext();

                var user = db.Utilisateurs.FirstOrDefault(u =>
                    u.NomUtilisateur == NomUtilisateur && u.MotDePasse == MotDePasse);

                if (user != null)
                {
                    MessageErreur = string.Empty;
                    MessageBox.Show($"Bienvenue {user.NomUtilisateur} !");
                }
                else
                {
                    MessageErreur = "Nom d'utilisateur ou mot de passe incorrect.";
                }
            }
            catch (System.Exception ex)
            {
                MessageErreur = "Erreur base de données : " + ex.Message;
            }
        }
    }
}
