using MaintenanceApp.Models;
using MaintenanceApp.Data;
using System.Collections.Generic;

namespace MaintenanceApp.Services
{
    public class MaintenanceService
    {
        private readonly MaintenanceRepository _repository = new MaintenanceRepository();

        public List<Maintenance> GetAllMaintenances()
        {
            return _repository.GetAll();
        }

        public Maintenance? GetMaintenanceById(int id)
        {
            return _repository.GetById(id);
        }

        public List<Maintenance> GetMaintenancesByEquipement(int equipementId)
        {
            return _repository.GetByEquipementId(equipementId);
        }

        public (bool Success, string? ErrorMessage) AddMaintenance(Maintenance maintenance)
        {
            try
            {
                _repository.Add(maintenance);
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

        public (bool Success, string? ErrorMessage) UpdateMaintenance(Maintenance maintenance)
        {
            try
            {
                if (_repository.Update(maintenance))
                    return (true, null);
                else
                    return (false, "Aucune ligne n'a été mise à jour. Vérifiez que la maintenance existe.");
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

        public (bool Success, string? ErrorMessage) DeleteMaintenance(int id)
        {
            try
            {
                if (_repository.Delete(id))
                    return (true, null);
                else
                    return (false, "Aucune ligne n'a été supprimée. Vérifiez que la maintenance existe.");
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
            if (ex.Number == 547)
            {
                return "Impossible d'effectuer cette opération à cause d'une contrainte de clé étrangère.";
            }

            return ex.Message;
        }
    }
}

