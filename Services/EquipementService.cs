using MaintenanceApp.Models;
using MaintenanceApp.Data;
using System.Collections.Generic;

namespace MaintenanceApp.Services
{
    public class EquipementService
    {
        private readonly EquipementRepository _repository = new EquipementRepository();

        public List<Equipement> GetAllEquipements()
        {
            return _repository.GetAll();
        }

        public Equipement? GetEquipementById(int id)
        {
            return _repository.GetById(id);
        }

        public (bool Success, string? ErrorMessage) AddEquipement(Equipement equipement)
        {
            try
            {
                _repository.Add(equipement);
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

        public (bool Success, string? ErrorMessage) UpdateEquipement(Equipement equipement)
        {
            try
            {
                if (_repository.Update(equipement))
                    return (true, null);
                else
                    return (false, "Aucune ligne n'a été mise à jour. Vérifiez que l'équipement existe.");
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

        public (bool Success, string? ErrorMessage) DeleteEquipement(int id)
        {
            try
            {
                if (_repository.Delete(id))
                    return (true, null);
                else
                    return (false, "Aucune ligne n'a été supprimée. Vérifiez que l'équipement existe.");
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
            if (ex.Number == 2627 || ex.Number == 2601)
            {
                if (ex.Message.Contains("Code"))
                    return "Ce code existe déjà. Veuillez utiliser un autre code.";
                return "Une valeur en double a été détectée. Veuillez vérifier les données saisies.";
            }
            
            if (ex.Number == 547)
            {
                return "Impossible de supprimer cet équipement car il est utilisé dans des maintenances.";
            }

            return ex.Message;
        }
    }
}

