using MaintenanceApp.Models;
using System.Text.RegularExpressions;

namespace MaintenanceApp.Validators
{
    public class EquipementValidator
    {
        public ValidationResult Validate(Equipement equipement)
        {
            var result = new ValidationResult();

            if (string.IsNullOrWhiteSpace(equipement.Code))
            {
                result.AddError("Code", "Le code est obligatoire.");
            }
            else if (equipement.Code.Length > 50)
            {
                result.AddError("Code", "Le code ne doit pas dépasser 50 caractères.");
            }

            if (string.IsNullOrWhiteSpace(equipement.Nom))
            {
                result.AddError("Nom", "Le nom est obligatoire.");
            }
            else if (equipement.Nom.Length > 200)
            {
                result.AddError("Nom", "Le nom ne doit pas dépasser 200 caractères.");
            }

            if (!string.IsNullOrWhiteSpace(equipement.Marque) && equipement.Marque.Length > 100)
            {
                result.AddError("Marque", "La marque ne doit pas dépasser 100 caractères.");
            }

            if (!string.IsNullOrWhiteSpace(equipement.Modele) && equipement.Modele.Length > 100)
            {
                result.AddError("Modele", "Le modèle ne doit pas dépasser 100 caractères.");
            }

            if (equipement.DateAchat.HasValue && equipement.DateAchat.Value > DateTime.Now)
            {
                result.AddError("DateAchat", "La date d'achat ne peut pas être dans le futur.");
            }

            if (!string.IsNullOrWhiteSpace(equipement.Statut))
            {
                var validStatuts = new[] { "Actif", "Inactif", "En maintenance", "Hors service" };
                if (!validStatuts.Contains(equipement.Statut))
                {
                    result.AddError("Statut", $"Le statut doit être l'un des suivants : {string.Join(", ", validStatuts)}");
                }
            }

            return result;
        }
    }

    public class ValidationResult
    {
        private readonly Dictionary<string, List<string>> _errors = new();

        public bool IsValid => _errors.Count == 0;
        public Dictionary<string, List<string>> Errors => _errors;

        public void AddError(string field, string message)
        {
            if (!_errors.ContainsKey(field))
            {
                _errors[field] = new List<string>();
            }
            _errors[field].Add(message);
        }

        public string GetErrorMessage()
        {
            var messages = new List<string>();
            foreach (var error in _errors)
            {
                messages.Add($"{error.Key}: {string.Join(", ", error.Value)}");
            }
            return string.Join("\n", messages);
        }
    }
}
