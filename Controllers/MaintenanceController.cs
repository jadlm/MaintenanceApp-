using MaintenanceApp.Models;
using MaintenanceApp.Services;
using MaintenanceApp.Validators;
using MaintenanceApp.Data;

namespace MaintenanceApp.Controllers
{
    public class MaintenanceController
    {
        private readonly MaintenanceService _service;
        private readonly MaintenanceValidator _validator;

        public MaintenanceController()
        {
            _service = new MaintenanceService();
            _validator = new MaintenanceValidator();
        }

        public (bool Success, string? ErrorMessage, List<Maintenance>? Data) GetAll()
        {
            try
            {
                var maintenances = _service.GetAllMaintenances();
                return (true, null, maintenances);
            }
            catch (Exception ex)
            {
                return (false, $"Erreur lors de la récupération des maintenances : {ex.Message}", null);
            }
        }

        public (bool Success, string? ErrorMessage, Maintenance? Data) GetById(int id)
        {
            try
            {
                var maintenance = _service.GetMaintenanceById(id);
                if (maintenance == null)
                {
                    return (false, "Maintenance non trouvée", null);
                }
                return (true, null, maintenance);
            }
            catch (Exception ex)
            {
                return (false, $"Erreur lors de la récupération de la maintenance : {ex.Message}", null);
            }
        }

        public (bool Success, string? ErrorMessage) Create(Maintenance maintenance)
        {
            // Validation
            var validationResult = _validator.Validate(maintenance);
            if (!validationResult.IsValid)
            {
                return (false, validationResult.GetErrorMessage());
            }

            // Création avec transaction
            try
            {
                using var transactionManager = new TransactionManager(new Database());
                try
                {
                    var result = _service.AddMaintenance(maintenance);
                    if (result.Success)
                    {
                        transactionManager.Commit();
                        return (true, null);
                    }
                    else
                    {
                        transactionManager.Rollback();
                        return (false, result.ErrorMessage);
                    }
                }
                catch
                {
                    transactionManager.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                return (false, $"Erreur lors de la création : {ex.Message}");
            }
        }

        public (bool Success, string? ErrorMessage) Update(Maintenance maintenance)
        {
            // Validation
            var validationResult = _validator.Validate(maintenance);
            if (!validationResult.IsValid)
            {
                return (false, validationResult.GetErrorMessage());
            }

            // Mise à jour avec transaction
            try
            {
                using var transactionManager = new TransactionManager(new Database());
                try
                {
                    var result = _service.UpdateMaintenance(maintenance);
                    if (result.Success)
                    {
                        transactionManager.Commit();
                        return (true, null);
                    }
                    else
                    {
                        transactionManager.Rollback();
                        return (false, result.ErrorMessage);
                    }
                }
                catch
                {
                    transactionManager.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                return (false, $"Erreur lors de la mise à jour : {ex.Message}");
            }
        }

        public (bool Success, string? ErrorMessage) Delete(int id)
        {
            try
            {
                using var transactionManager = new TransactionManager(new Database());
                try
                {
                    var result = _service.DeleteMaintenance(id);
                    if (result.Success)
                    {
                        transactionManager.Commit();
                        return (true, null);
                    }
                    else
                    {
                        transactionManager.Rollback();
                        return (false, result.ErrorMessage);
                    }
                }
                catch
                {
                    transactionManager.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                return (false, $"Erreur lors de la suppression : {ex.Message}");
            }
        }
    }
}
