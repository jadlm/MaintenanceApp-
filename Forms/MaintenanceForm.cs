using System;
using System.Linq;
using System.Windows.Forms;
using MaintenanceApp.Models;
using MaintenanceApp.Services;
using MaintenanceApp.Utils;
using System.IO;

namespace MaintenanceApp.Forms
{
    public partial class MaintenanceForm : Form
    {
        private readonly MaintenanceService _maintenanceService = new MaintenanceService();
        private readonly EquipementService _equipementService = new EquipementService();
        private readonly TechnicienService _technicienService = new TechnicienService();
        private Maintenance? _currentMaintenance;

        public MaintenanceForm()
        {
            InitializeComponent();
            UiTheme.ApplyDataGridTheme(dgvMaintenances);
            LoadMaintenances();
            LoadComboBoxes();
        }

        private void LoadMaintenances()
        {
            try
            {
                // Tester la connexion avant de charger les données
                var db = new MaintenanceApp.Data.Database();
                if (!db.TestConnection(out string? errorMsg))
                {
                    MessageBox.Show("Impossible de se connecter à la base de données.\n\n" +
                        "Vérifiez que SQL Server est démarré et que la base de données existe.\n\n" +
                        $"Détails : {errorMsg}", 
                        "Erreur de connexion", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                
                var maintenances = _maintenanceService.GetAllMaintenances();
                dgvMaintenances.DataSource = maintenances;
                if (dgvMaintenances.Columns["Id"] != null)
                    dgvMaintenances.Columns["Id"].Visible = false;
                if (dgvMaintenances.Columns["EquipementId"] != null)
                    dgvMaintenances.Columns["EquipementId"].Visible = false;
                if (dgvMaintenances.Columns["TechnicienId"] != null)
                    dgvMaintenances.Columns["TechnicienId"].Visible = false;
                dgvMaintenances.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Microsoft.Data.SqlClient.SqlException sqlEx)
            {
                string errorMessage = sqlEx.Number == 233 
                    ? "Erreur de connexion au serveur SQL Server.\n\n" +
                      "Solutions :\n" +
                      "1. Vérifiez que SQL Server est démarré (services.msc)\n" +
                      "2. Vérifiez les protocoles dans SQL Server Configuration Manager\n" +
                      "3. Exécutez le script CreateDatabase.sql"
                    : $"Erreur SQL ({sqlEx.Number}) : {sqlEx.Message}";
                
                MessageBox.Show("Erreur lors du chargement : " + errorMessage, "Erreur", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement : " + ex.Message, "Erreur", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadComboBoxes()
        {
            try
            {
                var equipements = _equipementService.GetAllEquipements();
                cmbEquipement.DataSource = equipements;
                cmbEquipement.DisplayMember = "Nom";
                cmbEquipement.ValueMember = "Id";

                var techniciens = _technicienService.GetAllTechniciens();
                cmbTechnicien.DataSource = techniciens;
                cmbTechnicien.DisplayMember = "NomComplet";
                cmbTechnicien.ValueMember = "Id";

                cmbTypeMaintenance.Items.AddRange(new[] { "Préventive", "Corrective", "Prédictive", "Amélioration" });
                cmbStatut.Items.AddRange(new[] { "Planifiée", "En cours", "Terminée", "Annulée" });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des listes : " + ex.Message, "Erreur", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            ClearForm();
            _currentMaintenance = null;
            btnEnregistrer.Text = "Ajouter";
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (dgvMaintenances.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner une maintenance", "Information", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var idValue = dgvMaintenances.SelectedRows[0].Cells["Id"].Value;
            if (idValue != null && int.TryParse(idValue.ToString(), out int id))
            {
                _currentMaintenance = _maintenanceService.GetMaintenanceById(id);
            }
            
            if (_currentMaintenance != null)
            {
                cmbEquipement.SelectedValue = _currentMaintenance.EquipementId;
                if (_currentMaintenance.TechnicienId.HasValue)
                    cmbTechnicien.SelectedValue = _currentMaintenance.TechnicienId.Value;
                cmbTypeMaintenance.Text = _currentMaintenance.TypeMaintenance;
                dtpDateMaintenance.Value = _currentMaintenance.DateMaintenance;
                txtDescription.Text = _currentMaintenance.Description;
                txtCout.Text = _currentMaintenance.Cout?.ToString() ?? "";
                cmbStatut.Text = _currentMaintenance.Statut;
                dtpDateFin.Value = _currentMaintenance.DateFin ?? DateTime.Now;
                dtpDateFin.Checked = _currentMaintenance.DateFin.HasValue;
                txtNotes.Text = _currentMaintenance.Notes ?? "";
                btnEnregistrer.Text = "Modifier";
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (dgvMaintenances.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner une maintenance", "Information", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show("Êtes-vous sûr de vouloir supprimer cette maintenance ?", 
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (result == DialogResult.Yes)
            {
                var idValue = dgvMaintenances.SelectedRows[0].Cells["Id"].Value;
                if (idValue != null && int.TryParse(idValue.ToString(), out int id))
                {
                    var deleteResult = _maintenanceService.DeleteMaintenance(id);
                    if (deleteResult.Success)
                    {
                        MessageBox.Show("Maintenance supprimée avec succès", "Succès", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadMaintenances();
                        ClearForm();
                    }
                    else
                    {
                        MessageBox.Show(deleteResult.ErrorMessage ?? "Erreur lors de la suppression", "Erreur", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            var maintenance = _currentMaintenance ?? new Maintenance();
            
            if (cmbEquipement.SelectedValue == null || !int.TryParse(cmbEquipement.SelectedValue.ToString(), out int equipementId))
            {
                MessageBox.Show("Veuillez sélectionner un équipement", "Validation", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            maintenance.EquipementId = equipementId;
            
            if (cmbTechnicien.SelectedValue != null && int.TryParse(cmbTechnicien.SelectedValue.ToString(), out int technicienId))
                maintenance.TechnicienId = technicienId;
            else
                maintenance.TechnicienId = null;
            maintenance.TypeMaintenance = cmbTypeMaintenance.Text;
            maintenance.DateMaintenance = dtpDateMaintenance.Value;
            maintenance.Description = txtDescription.Text.Trim();
            
            if (decimal.TryParse(txtCout.Text, out decimal cout))
                maintenance.Cout = cout;
            else
                maintenance.Cout = null;
            
            maintenance.Statut = cmbStatut.Text;
            maintenance.DateFin = dtpDateFin.Checked ? dtpDateFin.Value : null;
            maintenance.Notes = txtNotes.Text.Trim();

            var result = _currentMaintenance == null 
                ? _maintenanceService.AddMaintenance(maintenance)
                : _maintenanceService.UpdateMaintenance(maintenance);

            if (result.Success)
            {
                MessageBox.Show("Maintenance enregistrée avec succès", "Succès", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadMaintenances();
                ClearForm();
            }
            else
            {
                MessageBox.Show(result.ErrorMessage ?? "Erreur lors de l'enregistrement", "Erreur", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateForm()
        {
            if (cmbEquipement.SelectedValue == null)
            {
                MessageBox.Show("Veuillez sélectionner un équipement", "Validation", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(cmbTypeMaintenance.Text))
            {
                MessageBox.Show("Le type de maintenance est requis", "Validation", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                MessageBox.Show("La description est requise", "Validation", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            if (cmbEquipement.Items.Count > 0)
                cmbEquipement.SelectedIndex = 0;
            if (cmbTechnicien.Items.Count > 0)
                cmbTechnicien.SelectedIndex = 0;
            cmbTypeMaintenance.Text = "";
            dtpDateMaintenance.Value = DateTime.Now;
            txtDescription.Clear();
            txtCout.Clear();
            cmbStatut.Text = "Planifiée";
            dtpDateFin.Value = DateTime.Now;
            dtpDateFin.Checked = false;
            txtNotes.Clear();
            _currentMaintenance = null;
            btnEnregistrer.Text = "Ajouter";
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnGenererPDF_Click(object sender, EventArgs e)
        {
            try
            {
                // Récupérer toutes les maintenances
                var maintenances = _maintenanceService.GetAllMaintenances();
                
                if (maintenances.Count == 0)
                {
                    MessageBox.Show("Aucune maintenance à exporter.", "Information", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Demander où sauvegarder le fichier
                using var saveDialog = new SaveFileDialog
                {
                    Filter = "Fichiers PDF (*.pdf)|*.pdf",
                    FileName = $"RapportMaintenance_{DateTime.Now:yyyyMMdd_HHmmss}.pdf",
                    Title = "Enregistrer le rapport PDF"
                };

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    // Générer le PDF
                    var pdfService = new PdfService();
                    pdfService.GenerateMaintenanceReport(maintenances, saveDialog.FileName);

                    MessageBox.Show($"Rapport PDF généré avec succès !\n\nFichier : {saveDialog.FileName}", 
                        "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Ouvrir le fichier PDF
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = saveDialog.FileName,
                        UseShellExecute = true
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la génération du PDF :\n\n{ex.Message}", 
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

