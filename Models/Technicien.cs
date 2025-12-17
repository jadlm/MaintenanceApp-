namespace MaintenanceApp.Models
{
    public class Technicien
    {
        public int Id { get; set; }
        public string Matricule { get; set; } = string.Empty;
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        public string Specialite { get; set; } = string.Empty;
        public string Statut { get; set; } = "Actif";
        
        public string NomComplet => $"{Prenom} {Nom}";
    }
}

