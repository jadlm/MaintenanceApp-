namespace MaintenanceApp.Models
{
    public class Equipement
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Nom { get; set; } = string.Empty;
        public string Marque { get; set; } = string.Empty;
        public string Modele { get; set; } = string.Empty;
        public DateTime? DateAchat { get; set; }
        public string Statut { get; set; } = "Actif";
    }
}
