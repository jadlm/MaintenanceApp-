using MaintenanceApp.Services;
using MaintenanceApp.Models;
using MaintenanceApp.Data;

namespace MaintenanceApp.Examples
{
    /// <summary>
    /// Exemple d'utilisation du PdfService
    /// </summary>
    public class PdfServiceExample
    {
        public static void GenerateMaintenanceReportExample()
        {
            // Récupérer les maintenances depuis la base de données
            var maintenanceRepository = new MaintenanceRepository();
            var maintenances = maintenanceRepository.GetAll();

            // Créer le service PDF
            var pdfService = new PdfService();

            // Générer le rapport PDF
            string filePath = @"C:\Temp\RapportMaintenance.pdf";
            pdfService.GenerateMaintenanceReport(maintenances, filePath);

            Console.WriteLine($"Rapport PDF généré avec succès : {filePath}");
        }

        public static void GenerateEquipementReportExample()
        {
            // Récupérer les équipements depuis la base de données
            var equipementRepository = new EquipementRepository();
            var equipements = equipementRepository.GetAll();

            // Créer le service PDF
            var pdfService = new PdfService();

            // Générer le rapport PDF
            string filePath = @"C:\Temp\RapportEquipements.pdf";
            pdfService.GenerateEquipementReport(equipements, filePath);

            Console.WriteLine($"Rapport PDF généré avec succès : {filePath}");
        }
    }
}
