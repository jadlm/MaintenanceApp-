namespace MaintenanceApp.Models
{
    public class Maintenance
    {
        public int Id { get; set; }
        public int EquipementId { get; set; }
        public int? TechnicienId { get; set; }
        public string TypeMaintenance { get; set; } = string.Empty;
        public DateTime DateMaintenance { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal? Cout { get; set; }
        public string Statut { get; set; } = "Planifiée";
        public DateTime? DateFin { get; set; }
        public string? Notes { get; set; }
        
        // Navigation properties (for display)
        public string? EquipementNom { get; set; }
        public string? TechnicienNom { get; set; }
    }
}

