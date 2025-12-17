using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using MaintenanceApp.Models;
using MaintenanceApp.Services;
using MaintenanceApp.Utils;

namespace MaintenanceApp.Forms
{
    public partial class TechnicienForm : Form
    {
        private readonly TechnicienService _service = new TechnicienService();
        private Technicien? _currentTechnicien;

        public TechnicienForm()
        {
            InitializeComponent();
            UiTheme.ApplyDataGridTheme(dgvTechniciens);
            LoadTechniciens();
        }

        private void LoadTechniciens()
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
                
                var techniciens = _service.GetAllTechniciens();
                dgvTechniciens.DataSource = techniciens;
                if (dgvTechniciens.Columns["Id"] != null)
                    dgvTechniciens.Columns["Id"].Visible = false;
                if (dgvTechniciens.Columns["NomComplet"] != null)
                    dgvTechniciens.Columns["NomComplet"].Visible = false;
                dgvTechniciens.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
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
            _currentTechnicien = null;
            btnEnregistrer.Text = "Ajouter";
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (dgvTechniciens.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un technicien", "Information", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var idValue = dgvTechniciens.SelectedRows[0].Cells["Id"].Value;
            if (idValue != null && int.TryParse(idValue.ToString(), out int id))
            {
                _currentTechnicien = _service.GetTechnicienById(id);
            }
            
            if (_currentTechnicien != null)
            {
                txtMatricule.Text = _currentTechnicien.Matricule;
                txtNom.Text = _currentTechnicien.Nom;
                txtPrenom.Text = _currentTechnicien.Prenom;
                txtEmail.Text = _currentTechnicien.Email;
                txtTelephone.Text = _currentTechnicien.Telephone;
                txtSpecialite.Text = _currentTechnicien.Specialite;
                cmbStatut.Text = _currentTechnicien.Statut;
                btnEnregistrer.Text = "Modifier";
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (dgvTechniciens.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un technicien", "Information", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show("Êtes-vous sûr de vouloir supprimer ce technicien ?", 
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (result == DialogResult.Yes)
            {
                var idValue = dgvTechniciens.SelectedRows[0].Cells["Id"].Value;
                if (idValue != null && int.TryParse(idValue.ToString(), out int id))
                {
                    var deleteResult = _service.DeleteTechnicien(id);
                    if (deleteResult.Success)
                    {
                        MessageBox.Show("Technicien supprimé avec succès", "Succès", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadTechniciens();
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

            var technicien = _currentTechnicien ?? new Technicien();
            technicien.Matricule = txtMatricule.Text.Trim();
            technicien.Nom = txtNom.Text.Trim();
            technicien.Prenom = txtPrenom.Text.Trim();
            technicien.Email = txtEmail.Text.Trim();
            technicien.Telephone = txtTelephone.Text.Trim();
            technicien.Specialite = txtSpecialite.Text.Trim();
            technicien.Statut = cmbStatut.Text;

            var result = _currentTechnicien == null 
                ? _service.AddTechnicien(technicien)
                : _service.UpdateTechnicien(technicien);

            if (result.Success)
            {
                MessageBox.Show("Technicien enregistré avec succès", "Succès", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadTechniciens();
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
            if (string.IsNullOrWhiteSpace(txtMatricule.Text))
            {
                MessageBox.Show("Le matricule est requis", "Validation", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatricule.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNom.Text))
            {
                MessageBox.Show("Le nom est requis", "Validation", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNom.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPrenom.Text))
            {
                MessageBox.Show("Le prénom est requis", "Validation", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrenom.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                try
                {
                    var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                    if (!emailRegex.IsMatch(txtEmail.Text))
                    {
                        MessageBox.Show("L'email n'est pas valide", "Validation", 
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtEmail.Focus();
                        return false;
                    }
                }
                catch
                {
                    // Ignore regex errors
                }
            }

            if (!string.IsNullOrWhiteSpace(txtTelephone.Text))
            {
                try
                {
                    var phoneRegex = new Regex(@"^[\d\s\-\+\(\)]+$");
                    if (!phoneRegex.IsMatch(txtTelephone.Text))
                    {
                        MessageBox.Show("Le téléphone n'est pas valide", "Validation", 
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtTelephone.Focus();
                        return false;
                    }
                }
                catch
                {
                    // Ignore regex errors
                }
            }

            return true;
        }

        private void ClearForm()
        {
            txtMatricule.Clear();
            txtNom.Clear();
            txtPrenom.Clear();
            txtEmail.Clear();
            txtTelephone.Clear();
            txtSpecialite.Clear();
            cmbStatut.Text = "Actif";
            _currentTechnicien = null;
            btnEnregistrer.Text = "Ajouter";
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

