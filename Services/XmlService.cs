using System.Xml.Linq;
using MaintenanceApp.Models;

namespace MaintenanceApp.Services
{
    public class XmlService
    {
        public void ExportEquipementsToXml(List<Equipement> equipements, string filePath)
        {
            var root = new XElement("Equipements",
                from equipement in equipements
                select new XElement("Equipement",
                    new XElement("Id", equipement.Id),
                    new XElement("Code", equipement.Code),
                    new XElement("Nom", equipement.Nom),
                    new XElement("Marque", equipement.Marque ?? ""),
                    new XElement("Modele", equipement.Modele ?? ""),
                    new XElement("DateAchat", equipement.DateAchat?.ToString("yyyy-MM-dd") ?? ""),
                    new XElement("Statut", equipement.Statut)
                )
            );

            var document = new XDocument(
                new XDeclaration("1.0", "utf-8", "yes"),
                root
            );

            document.Save(filePath);
        }

        public List<Equipement> ImportEquipementsFromXml(string filePath)
        {
            var document = XDocument.Load(filePath);
            var equipements = new List<Equipement>();

            foreach (var element in document.Root?.Elements("Equipement") ?? Enumerable.Empty<XElement>())
            {
                var equipement = new Equipement
                {
                    Id = int.TryParse(element.Element("Id")?.Value, out var id) ? id : 0,
                    Code = element.Element("Code")?.Value ?? "",
                    Nom = element.Element("Nom")?.Value ?? "",
                    Marque = element.Element("Marque")?.Value ?? "",
                    Modele = element.Element("Modele")?.Value ?? "",
                    Statut = element.Element("Statut")?.Value ?? "Actif"
                };

                if (DateTime.TryParse(element.Element("DateAchat")?.Value, out var date))
                {
                    equipement.DateAchat = date;
                }

                equipements.Add(equipement);
            }

            return equipements;
        }

        public void ExportMaintenancesToXml(List<Maintenance> maintenances, string filePath)
        {
            var root = new XElement("Maintenances",
                from maintenance in maintenances
                select new XElement("Maintenance",
                    new XElement("Id", maintenance.Id),
                    new XElement("EquipementId", maintenance.EquipementId),
                    new XElement("TechnicienId", maintenance.TechnicienId?.ToString() ?? ""),
                    new XElement("TypeMaintenance", maintenance.TypeMaintenance),
                    new XElement("DateMaintenance", maintenance.DateMaintenance.ToString("yyyy-MM-dd HH:mm:ss")),
                    new XElement("Description", maintenance.Description),
                    new XElement("Cout", maintenance.Cout?.ToString() ?? ""),
                    new XElement("Statut", maintenance.Statut),
                    new XElement("DateFin", maintenance.DateFin?.ToString("yyyy-MM-dd HH:mm:ss") ?? ""),
                    new XElement("Notes", maintenance.Notes ?? "")
                )
            );

            var document = new XDocument(
                new XDeclaration("1.0", "utf-8", "yes"),
                root
            );

            document.Save(filePath);
        }

        public List<Maintenance> ImportMaintenancesFromXml(string filePath)
        {
            var document = XDocument.Load(filePath);
            var maintenances = new List<Maintenance>();

            foreach (var element in document.Root?.Elements("Maintenance") ?? Enumerable.Empty<XElement>())
            {
                var maintenance = new Maintenance
                {
                    Id = int.TryParse(element.Element("Id")?.Value, out var id) ? id : 0,
                    EquipementId = int.TryParse(element.Element("EquipementId")?.Value, out var eqId) ? eqId : 0,
                    TypeMaintenance = element.Element("TypeMaintenance")?.Value ?? "",
                    Description = element.Element("Description")?.Value ?? "",
                    Statut = element.Element("Statut")?.Value ?? "Planifiée"
                };

                if (int.TryParse(element.Element("TechnicienId")?.Value, out var techId) && techId > 0)
                {
                    maintenance.TechnicienId = techId;
                }

                if (DateTime.TryParse(element.Element("DateMaintenance")?.Value, out var date))
                {
                    maintenance.DateMaintenance = date;
                }

                if (DateTime.TryParse(element.Element("DateFin")?.Value, out var dateFin))
                {
                    maintenance.DateFin = dateFin;
                }

                if (decimal.TryParse(element.Element("Cout")?.Value, out var cout))
                {
                    maintenance.Cout = cout;
                }

                maintenance.Notes = element.Element("Notes")?.Value;

                maintenances.Add(maintenance);
            }

            return maintenances;
        }
    }
}
