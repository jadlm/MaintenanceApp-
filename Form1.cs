using System;
using System.Windows.Forms;
using MaintenanceApp.Forms;
using MaintenanceApp.Services;

namespace MaintenanceApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }

        private void btnEquipements_Click(object sender, EventArgs e)
        {
            using var form = new EquipementForm();
            form.ShowDialog();
        }

        private void btnMaintenances_Click(object sender, EventArgs e)
        {
            using var form = new MaintenanceForm();
            form.ShowDialog();
        }

        private void btnTechniciens_Click(object sender, EventArgs e)
        {
            using var form = new TechnicienForm();
            form.ShowDialog();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            // Afficher les informations de l'utilisateur connecté
            var authService = AuthService.Instance;
            if (authService.IsAuthenticated && authService.CurrentUser != null)
            {
                var user = authService.CurrentUser;
                lblStatus.Text = $"✓ Connecté en tant que : {user.Username} ({user.Role})";
                lblStatus.ForeColor = System.Drawing.Color.Green;
            }
            else
            {
                // Si pas connecté, retourner au login
                MessageBox.Show("Vous devez être connecté pour accéder à l'application.", 
                    "Authentification requise", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            // Test de connexion à la base de données
            var db = new MaintenanceApp.Data.Database();
            
            if (db.TestConnection(out string? errorMessage))
            {
                // Connexion DB OK (déjà affiché ci-dessus)
            }
            else
            {
                lblStatus.Text = "✗ Erreur de connexion à la base de données";
                lblStatus.ForeColor = System.Drawing.Color.Red;
                
                try
                {
                    // Essayer une dernière fois avec la connexion pour obtenir l'erreur SQL détaillée
                    using var conn = db.GetConnection();
                    conn.Open();
                }
                catch (Microsoft.Data.SqlClient.SqlException sqlEx)
                {
                    string detailedErrorMessage = GetSqlErrorMessage(sqlEx);
                    MessageBox.Show(detailedErrorMessage, "Erreur de connexion", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch
                {
                    MessageBox.Show($"Erreur de connexion à la base de données.\n\n{errorMessage}\n\n" +
                        "Solutions possibles :\n" +
                        "1. Vérifiez que SQL Server est démarré\n" +
                        "2. Vérifiez que la base de données existe\n" +
                        "3. Essayez d'exécuter le script CreateDatabase.sql", 
                        "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private string GetSqlErrorMessage(Microsoft.Data.SqlClient.SqlException ex)
        {
            string baseMessage = "Erreur de connexion à la base de données.\n\n";
            
            switch (ex.Number)
            {
                case 2: // Timeout
                    return baseMessage + "Le serveur SQL Server ne répond pas.\n\n" +
                           "Vérifications à faire :\n" +
                           "1. SQL Server est-il démarré ?\n" +
                           "2. Le nom du serveur est-il correct ?\n" +
                           "3. Le pare-feu bloque-t-il la connexion ?";
                
                case 18456: // Login failed
                    return baseMessage + "Échec de l'authentification.\n\n" +
                           "Vérifications à faire :\n" +
                           "1. L'utilisateur 'maint_app' existe-t-il ?\n" +
                           "2. Le mot de passe est-il correct ?\n" +
                           "3. L'authentification SQL Server est-elle activée ?\n\n" +
                           "Solution : Exécutez le script CreateDatabase.sql pour créer l'utilisateur.";
                
                case 4060: // Cannot open database
                    return baseMessage + "La base de données 'MaintenanceDB' n'existe pas.\n\n" +
                           "Solution : Exécutez le script CreateDatabase.sql pour créer la base de données.";
                
                case 233: // Process endpoint error (Shared Memory Provider)
                    return baseMessage + "Erreur de protocole de connexion.\n\n" +
                           "Le serveur SQL Server a été contacté mais la connexion a échoué.\n\n" +
                           "Solutions à essayer :\n\n" +
                           "1. Vérifiez que SQL Server est démarré :\n" +
                           "   - Ouvrez 'Services' (Windows + R → services.msc)\n" +
                           "   - Recherchez 'SQL Server (SQLEXPRESS)'\n" +
                           "   - Si arrêté, cliquez droit → Démarrer\n\n" +
                           "2. Vérifiez les protocoles SQL Server :\n" +
                           "   - Ouvrez 'SQL Server Configuration Manager'\n" +
                           "   - Configuration du réseau SQL Server → Protocoles pour SQLEXPRESS\n" +
                           "   - Assurez-vous que 'TCP/IP' est Activé\n" +
                           "   - Assurez-vous que 'Mémoire partagée' est Activé\n" +
                           "   - Redémarrez SQL Server\n\n" +
                           "3. Essayez avec TCP/IP au lieu de Shared Memory :\n" +
                           "   Ajoutez ';Encrypt=False' à la chaîne de connexion\n\n" +
                           "4. Vérifiez que l'utilisateur 'maint_app' existe :\n" +
                           "   - Exécutez le script CreateDatabase.sql dans SSMS";
                
                case 53: // Network path not found
                case -1: // Connection error
                    return baseMessage + "Impossible de se connecter au serveur.\n\n" +
                           "Vérifications à faire :\n" +
                           "1. SQL Server est-il démarré ? (Services → SQL Server (SQLEXPRESS))\n" +
                           "2. Le nom du serveur 'DESKTOP-FCTAV1S\\SQLEXPRESS' est-il correct ?\n" +
                           "3. SQL Server Browser est-il démarré ?\n\n" +
                           "Pour démarrer SQL Server :\n" +
                           "- Ouvrez 'Services' (services.msc)\n" +
                           "- Démarrez 'SQL Server (SQLEXPRESS)'";
                
                default:
                    return baseMessage + $"Erreur SQL ({ex.Number}) : {ex.Message}\n\n" +
                           "Vérifications à faire :\n" +
                           "1. SQL Server est-il démarré ?\n" +
                           "2. La base de données existe-t-elle ?\n" +
                           "3. L'utilisateur a-t-il les permissions nécessaires ?";
            }
        }

        private void btnDeconnexion_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Êtes-vous sûr de vouloir vous déconnecter ?", 
                "Déconnexion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                var authService = AuthService.Instance;
                authService.Logout();
                
                this.Hide();
                using var loginForm = new LoginForm();
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    this.Close();
                }
                else
                {
                    Application.Exit();
                }
            }
        }
    }
}
