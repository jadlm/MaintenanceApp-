using MaintenanceApp.Models;
using MaintenanceApp.Services;
using MaintenanceApp.Validators;
using MaintenanceApp.Data;

namespace MaintenanceApp.Controllers
{
    public class TechnicienController
    {
        private readonly TechnicienService _service;
        private readonly TechnicienValidator _validator;

        public TechnicienController()
        {
            _service = new TechnicienService();
            _validator = new TechnicienValidator();
        }

        public (bool Success, string? ErrorMessage, List<Technicien>? Data) GetAll()
        {
            try
            {
                var techniciens = _service.GetAllTechniciens();
                return (true, null, techniciens);
            }
            catch (Exception ex)
            {
                return (false, $"Erreur lors de la récupération des techniciens : {ex.Message}", null);
            }
        }

        public (bool Success, string? ErrorMessage, Technicien? Data) GetById(int id)
        {
            try
            {
                var technicien = _service.GetTechnicienById(id);
                if (technicien == null)
                {
                    return (false, "Technicien non trouvé", null);
                }
                return (true, null, technicien);
            }
            catch (Exception ex)
            {
                return (false, $"Erreur lors de la récupération du technicien : {ex.Message}", null);
            }
        }

        public (bool Success, string? ErrorMessage) Create(Technicien technicien)
        {
            // Validation
            var validationResult = _validator.Validate(technicien);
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
                    var result = _service.AddTechnicien(technicien);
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

        public (bool Success, string? ErrorMessage) Update(Technicien technicien)
        {
            // Validation
            var validationResult = _validator.Validate(technicien);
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
                    var result = _service.UpdateTechnicien(technicien);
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
                    var result = _service.DeleteTechnicien(id);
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
