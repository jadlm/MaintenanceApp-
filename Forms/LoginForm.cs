using System;
using System.Windows.Forms;
using MaintenanceApp.Controllers;
using MaintenanceApp.Services;
using MaintenanceApp.Utils;

namespace MaintenanceApp.Forms
{
    public partial class LoginForm : Form
    {
        private readonly AuthController _authController = new AuthController();
        private readonly AuthService _authService = AuthService.Instance;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Veuillez saisir un nom d'utilisateur.", "Validation", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Veuillez saisir un mot de passe.", "Validation", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            // Désactiver le bouton pendant la connexion
            btnLogin.Enabled = false;
            lblStatus.Text = "Connexion en cours...";
            lblStatus.ForeColor = System.Drawing.Color.Blue;
            Application.DoEvents();

            try
            {
                // Nettoyer les entrées
                username = username.Trim();
                password = password.Trim();
                
                var result = _authController.Login(username, password);

                if (result.Success)
                {
                    lblStatus.Text = "✓ Connexion réussie";
                    lblStatus.ForeColor = System.Drawing.Color.Green;
                    
                    // Ouvrir le formulaire principal
                    this.DialogResult = DialogResult.OK;
                    this.Hide();
                    var mainForm = new Form1();
                    mainForm.FormClosed += (s, args) => this.Close();
                    mainForm.Show();
                }
                else
                {
                    lblStatus.Text = "✗ " + (result.ErrorMessage ?? "Échec de la connexion");
                    lblStatus.ForeColor = System.Drawing.Color.Red;
                    MessageBox.Show(result.ErrorMessage ?? "Nom d'utilisateur ou mot de passe incorrect.", 
                        "Erreur de connexion", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "✗ Erreur";
                lblStatus.ForeColor = System.Drawing.Color.Red;
                
                // Afficher les détails de débogage
                var debugInfo = DebugAuth.TestAuthentication(username, password);
                var errorMessage = $"Erreur lors de la connexion :\n\n{ex.Message}\n\n" +
                                 "=== DÉTAILS DE DÉBOGAGE ===\n" +
                                 debugInfo;
                
                MessageBox.Show(errorMessage, 
                    "Erreur de connexion - Détails", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin_Click(sender, e);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void txtUsername_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtPassword.Focus();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            txtUsername.Focus();
        }
    }
}
