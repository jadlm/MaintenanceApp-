using System;
using System.Linq;
using System.Windows.Forms;
using MaintenanceApp.Models;
using MaintenanceApp.Services;
using MaintenanceApp.Utils;
using System.IO;

namespace MaintenanceApp.Forms
{
    public partial class EquipementForm : Form
    {
        private readonly EquipementService _service = new EquipementService();
        private Equipement? _currentEquipement;

        public EquipementForm()
        {
            InitializeComponent();
            UiTheme.ApplyDataGridTheme(dgvEquipements);
            LoadEquipements();
        }

        private void LoadEquipements()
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
                
                var equipements = _service.GetAllEquipements();
                dgvEquipements.DataSource = equipements;
                if (dgvEquipements.Columns["Id"] != null)
                    dgvEquipements.Columns["Id"].Visible = false;
                dgvEquipements.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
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

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            ClearForm();
            _currentEquipement = null;
            btnEnregistrer.Text = "Ajouter";
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (dgvEquipements.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un équipement", "Information", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var idValue = dgvEquipements.SelectedRows[0].Cells["Id"].Value;
            if (idValue != null && int.TryParse(idValue.ToString(), out int id))
            {
                _currentEquipement = _service.GetEquipementById(id);
            }
            
            if (_currentEquipement != null)
            {
                txtCode.Text = _currentEquipement.Code;
                txtNom.Text = _currentEquipement.Nom;
                txtMarque.Text = _currentEquipement.Marque;
                txtModele.Text = _currentEquipement.Modele;
                dtpDateAchat.Value = _currentEquipement.DateAchat ?? DateTime.Now;
                dtpDateAchat.Checked = _currentEquipement.DateAchat.HasValue;
                cmbStatut.Text = _currentEquipement.Statut;
                btnEnregistrer.Text = "Modifier";
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (dgvEquipements.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un équipement", "Information", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show("Êtes-vous sûr de vouloir supprimer cet équipement ?", 
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (result == DialogResult.Yes)
            {
                var idValue = dgvEquipements.SelectedRows[0].Cells["Id"].Value;
                if (idValue != null && int.TryParse(idValue.ToString(), out int id))
                {
                    var deleteResult = _service.DeleteEquipement(id);
                    if (deleteResult.Success)
                    {
                        MessageBox.Show("Équipement supprimé avec succès", "Succès", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadEquipements();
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

            var equipement = _currentEquipement ?? new Equipement();
            equipement.Code = txtCode.Text.Trim();
            equipement.Nom = txtNom.Text.Trim();
            equipement.Marque = txtMarque.Text.Trim();
            equipement.Modele = txtModele.Text.Trim();
            equipement.DateAchat = dtpDateAchat.Checked ? dtpDateAchat.Value : null;
            equipement.Statut = cmbStatut.Text;

            var result = _currentEquipement == null 
                ? _service.AddEquipement(equipement)
                : _service.UpdateEquipement(equipement);

            if (result.Success)
            {
                MessageBox.Show("Équipement enregistré avec succès", "Succès", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadEquipements();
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
            if (string.IsNullOrWhiteSpace(txtCode.Text))
            {
                MessageBox.Show("Le code est requis", "Validation", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCode.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNom.Text))
            {
                MessageBox.Show("Le nom est requis", "Validation", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNom.Focus();
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            txtCode.Clear();
            txtNom.Clear();
            txtMarque.Clear();
            txtModele.Clear();
            dtpDateAchat.Value = DateTime.Now;
            dtpDateAchat.Checked = false;
            cmbStatut.Text = "Actif";
            _currentEquipement = null;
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
                // Récupérer tous les équipements
                var equipements = _service.GetAllEquipements();
                
                if (equipements.Count == 0)
                {
                    MessageBox.Show("Aucun équipement à exporter.", "Information", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Demander où sauvegarder le fichier
                using var saveDialog = new SaveFileDialog
                {
                    Filter = "Fichiers PDF (*.pdf)|*.pdf",
                    FileName = $"RapportEquipements_{DateTime.Now:yyyyMMdd_HHmmss}.pdf",
                    Title = "Enregistrer le rapport PDF"
                };

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    // Générer le PDF
                    var pdfService = new PdfService();
                    pdfService.GenerateEquipementReport(equipements, saveDialog.FileName);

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

