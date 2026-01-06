namespace Abdoul_Ibrahima_Josue_UA2.Model
{
    public class Utilisateur
    {
        public int Id { get; set; }
        public required string NomUtilisateur { get; set; }
        public required string MotDePasse { get; set; }

        // Nom + prénom dans une seule chaîne
        public string NomComplet { get; set; }
        public string Email { get; set; }
    }
}
