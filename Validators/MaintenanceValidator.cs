using MaintenanceApp.Models;

namespace MaintenanceApp.Validators
{
    public class MaintenanceValidator
    {
        public ValidationResult Validate(Maintenance maintenance)
        {
            var result = new ValidationResult();

            if (maintenance.EquipementId <= 0)
            {
                result.AddError("EquipementId", "L'équipement est obligatoire.");
            }

            if (string.IsNullOrWhiteSpace(maintenance.TypeMaintenance))
            {
                result.AddError("TypeMaintenance", "Le type de maintenance est obligatoire.");
            }
            else
            {
                var validTypes = new[] { "Préventive", "Corrective", "Prédictive", "Conditionnelle" };
                if (!validTypes.Contains(maintenance.TypeMaintenance))
                {
                    result.AddError("TypeMaintenance", $"Le type doit être l'un des suivants : {string.Join(", ", validTypes)}");
                }
            }

            if (maintenance.DateMaintenance == default)
            {
                result.AddError("DateMaintenance", "La date de maintenance est obligatoire.");
            }

            if (string.IsNullOrWhiteSpace(maintenance.Description))
            {
                result.AddError("Description", "La description est obligatoire.");
            }
            else if (maintenance.Description.Length > 4000)
            {
                result.AddError("Description", "La description ne doit pas dépasser 4000 caractères.");
            }

            if (maintenance.Cout.HasValue && maintenance.Cout.Value < 0)
            {
                result.AddError("Cout", "Le coût ne peut pas être négatif.");
            }

            if (maintenance.DateFin.HasValue && maintenance.DateFin.Value < maintenance.DateMaintenance)
            {
                result.AddError("DateFin", "La date de fin ne peut pas être antérieure à la date de début.");
            }

            if (!string.IsNullOrWhiteSpace(maintenance.Statut))
            {
                var validStatuts = new[] { "Planifiée", "En cours", "Terminée", "Annulée" };
                if (!validStatuts.Contains(maintenance.Statut))
                {
                    result.AddError("Statut", $"Le statut doit être l'un des suivants : {string.Join(", ", validStatuts)}");
                }
            }

            return result;
        }
    }
}
