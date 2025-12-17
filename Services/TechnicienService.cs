using MaintenanceApp.Models;
using MaintenanceApp.Data;
using System.Collections.Generic;

namespace MaintenanceApp.Services
{
    public class TechnicienService
    {
        private readonly TechnicienRepository _repository = new TechnicienRepository();

        public List<Technicien> GetAllTechniciens()
        {
            return _repository.GetAll();
        }

        public Technicien? GetTechnicienById(int id)
        {
            return _repository.GetById(id);
        }

        public (bool Success, string? ErrorMessage) AddTechnicien(Technicien technicien)
        {
            try
            {
                _repository.Add(technicien);
                return (true, null);
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                string errorMessage = GetErrorMessage(ex);
                return (false, errorMessage);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool Success, string? ErrorMessage) UpdateTechnicien(Technicien technicien)
        {
            try
            {
                if (_repository.Update(technicien))
                    return (true, null);
                else
                    return (false, "Aucune ligne n'a été mise à jour. Vérifiez que le technicien existe.");
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                string errorMessage = GetErrorMessage(ex);
                return (false, errorMessage);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool Success, string? ErrorMessage) DeleteTechnicien(int id)
        {
            try
            {
                if (_repository.Delete(id))
                    return (true, null);
                else
                    return (false, "Aucune ligne n'a été supprimée. Vérifiez que le technicien existe.");
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                string errorMessage = GetErrorMessage(ex);
                return (false, errorMessage);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        private string GetErrorMessage(Microsoft.Data.SqlClient.SqlException ex)
        {
            // Erreur de contrainte d'unicité
            if (ex.Number == 2627 || ex.Number == 2601)
            {
                if (ex.Message.Contains("Matricule"))
                    return "Ce matricule existe déjà. Veuillez utiliser un autre matricule.";
                return "Une valeur en double a été détectée. Veuillez vérifier les données saisies.";
            }
            
            // Erreur de contrainte de clé étrangère
            if (ex.Number == 547)
            {
                return "Impossible de supprimer ou modifier cet enregistrement car il est utilisé ailleurs.";
            }

            return ex.Message;
        }
    }
}

