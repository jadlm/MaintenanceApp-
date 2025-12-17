using MaintenanceApp.Models;
using System.Text.RegularExpressions;

namespace MaintenanceApp.Validators
{
    public class TechnicienValidator
    {
        public ValidationResult Validate(Technicien technicien)
        {
            var result = new ValidationResult();

            if (string.IsNullOrWhiteSpace(technicien.Matricule))
            {
                result.AddError("Matricule", "Le matricule est obligatoire.");
            }
            else if (technicien.Matricule.Length > 50)
            {
                result.AddError("Matricule", "Le matricule ne doit pas dépasser 50 caractères.");
            }

            if (string.IsNullOrWhiteSpace(technicien.Nom))
            {
                result.AddError("Nom", "Le nom est obligatoire.");
            }
            else if (technicien.Nom.Length > 100)
            {
                result.AddError("Nom", "Le nom ne doit pas dépasser 100 caractères.");
            }

            if (string.IsNullOrWhiteSpace(technicien.Prenom))
            {
                result.AddError("Prenom", "Le prénom est obligatoire.");
            }
            else if (technicien.Prenom.Length > 100)
            {
                result.AddError("Prenom", "Le prénom ne doit pas dépasser 100 caractères.");
            }

            if (!string.IsNullOrWhiteSpace(technicien.Email))
            {
                if (!IsValidEmail(technicien.Email))
                {
                    result.AddError("Email", "L'adresse email n'est pas valide.");
                }
                else if (technicien.Email.Length > 200)
                {
                    result.AddError("Email", "L'email ne doit pas dépasser 200 caractères.");
                }
            }

            if (!string.IsNullOrWhiteSpace(technicien.Telephone) && technicien.Telephone.Length > 50)
            {
                result.AddError("Telephone", "Le téléphone ne doit pas dépasser 50 caractères.");
            }

            if (!string.IsNullOrWhiteSpace(technicien.Specialite) && technicien.Specialite.Length > 200)
            {
                result.AddError("Specialite", "La spécialité ne doit pas dépasser 200 caractères.");
            }

            if (!string.IsNullOrWhiteSpace(technicien.Statut))
            {
                var validStatuts = new[] { "Actif", "Inactif", "Congé", "Retraité" };
                if (!validStatuts.Contains(technicien.Statut))
                {
                    result.AddError("Statut", $"Le statut doit être l'un des suivants : {string.Join(", ", validStatuts)}");
                }
            }

            return result;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);
                return regex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }
    }
}
