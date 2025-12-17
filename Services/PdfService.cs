using iTextSharp.text;
using iTextSharp.text.pdf;
using MaintenanceApp.Models;
using System.IO;

namespace MaintenanceApp.Services
{
    public class PdfService
    {
        public void GenerateMaintenanceReport(List<Maintenance> maintenances, string filePath)
        {
            using var fileStream = new FileStream(filePath, FileMode.Create);
            var document = new Document(PageSize.A4, 50, 50, 25, 25);
            var writer = PdfWriter.GetInstance(document, fileStream);

            document.Open();

            // Titre
            var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, BaseColor.BLUE);
            var title = new Paragraph("Rapport de Maintenance", titleFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 20
            };
            document.Add(title);

            // Date de génération
            var dateFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);
            var dateParagraph = new Paragraph($"Généré le : {DateTime.Now:dd/MM/yyyy HH:mm}", dateFont)
            {
                SpacingAfter = 20
            };
            document.Add(dateParagraph);

            // Tableau
            var table = new PdfPTable(6)
            {
                WidthPercentage = 100,
                SpacingBefore = 10
            };

            // En-têtes
            var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
            table.AddCell(new PdfPCell(new Phrase("ID", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
            table.AddCell(new PdfPCell(new Phrase("Équipement", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
            table.AddCell(new PdfPCell(new Phrase("Type", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
            table.AddCell(new PdfPCell(new Phrase("Date", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
            table.AddCell(new PdfPCell(new Phrase("Statut", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
            table.AddCell(new PdfPCell(new Phrase("Coût", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });

            // Données
            var cellFont = FontFactory.GetFont(FontFactory.HELVETICA, 9);
            foreach (var maintenance in maintenances)
            {
                table.AddCell(new PdfPCell(new Phrase(maintenance.Id.ToString(), cellFont)));
                table.AddCell(new PdfPCell(new Phrase(maintenance.EquipementNom ?? "N/A", cellFont)));
                table.AddCell(new PdfPCell(new Phrase(maintenance.TypeMaintenance, cellFont)));
                table.AddCell(new PdfPCell(new Phrase(maintenance.DateMaintenance.ToString("dd/MM/yyyy"), cellFont)));
                table.AddCell(new PdfPCell(new Phrase(maintenance.Statut, cellFont)));
                table.AddCell(new PdfPCell(new Phrase(maintenance.Cout?.ToString("C") ?? "N/A", cellFont)));
            }

            document.Add(table);

            // Total
            var total = maintenances.Where(m => m.Cout.HasValue).Sum(m => m.Cout!.Value);
            var totalParagraph = new Paragraph($"Total des coûts : {total:C}", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12))
            {
                SpacingBefore = 20,
                Alignment = Element.ALIGN_RIGHT
            };
            document.Add(totalParagraph);

            document.Close();
        }

        public void GenerateEquipementReport(List<Equipement> equipements, string filePath)
        {
            using var fileStream = new FileStream(filePath, FileMode.Create);
            var document = new Document(PageSize.A4, 50, 50, 25, 25);
            var writer = PdfWriter.GetInstance(document, fileStream);

            document.Open();

            var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, BaseColor.BLUE);
            var title = new Paragraph("Rapport des Équipements", titleFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 20
            };
            document.Add(title);

            var table = new PdfPTable(5)
            {
                WidthPercentage = 100,
                SpacingBefore = 10
            };

            var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
            table.AddCell(new PdfPCell(new Phrase("Code", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
            table.AddCell(new PdfPCell(new Phrase("Nom", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
            table.AddCell(new PdfPCell(new Phrase("Marque", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
            table.AddCell(new PdfPCell(new Phrase("Modèle", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
            table.AddCell(new PdfPCell(new Phrase("Statut", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });

            var cellFont = FontFactory.GetFont(FontFactory.HELVETICA, 9);
            foreach (var equipement in equipements)
            {
                table.AddCell(new PdfPCell(new Phrase(equipement.Code, cellFont)));
                table.AddCell(new PdfPCell(new Phrase(equipement.Nom, cellFont)));
                table.AddCell(new PdfPCell(new Phrase(equipement.Marque, cellFont)));
                table.AddCell(new PdfPCell(new Phrase(equipement.Modele, cellFont)));
                table.AddCell(new PdfPCell(new Phrase(equipement.Statut, cellFont)));
            }

            document.Add(table);
            document.Close();
        }
    }
}
