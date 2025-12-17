using MaintenanceApp.Models;
using MaintenanceApp.Services;
using MaintenanceApp.Validators;
using MaintenanceApp.Data;

namespace MaintenanceApp.Controllers
{
    public class EquipementController
    {
        private readonly EquipementService _service;
        private readonly EquipementValidator _validator;

        public EquipementController()
        {
            _service = new EquipementService();
            _validator = new EquipementValidator();
        }

        public (bool Success, string? ErrorMessage, List<Equipement>? Data) GetAll()
        {
            try
            {
                var equipements = _service.GetAllEquipements();
                return (true, null, equipements);
            }
            catch (Exception ex)
            {
                return (false, $"Erreur lors de la récupération des équipements : {ex.Message}", null);
            }
        }

        public (bool Success, string? ErrorMessage, Equipement? Data) GetById(int id)
        {
            try
            {
                var equipement = _service.GetEquipementById(id);
                if (equipement == null)
                {
                    return (false, "Équipement non trouvé", null);
                }
                return (true, null, equipement);
            }
            catch (Exception ex)
            {
                return (false, $"Erreur lors de la récupération de l'équipement : {ex.Message}", null);
            }
        }

        public (bool Success, string? ErrorMessage) Create(Equipement equipement)
        {
            // Validation
            var validationResult = _validator.Validate(equipement);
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
                    var result = _service.AddEquipement(equipement);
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

        public (bool Success, string? ErrorMessage) Update(Equipement equipement)
        {
            // Validation
            var validationResult = _validator.Validate(equipement);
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
                    var result = _service.UpdateEquipement(equipement);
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
                    var result = _service.DeleteEquipement(id);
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
