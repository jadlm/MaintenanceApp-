using MaintenanceApp.Forms;

namespace MaintenanceApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            
            // Afficher le formulaire de connexion en premier
            using var loginForm = new LoginForm();
            Application.Run(loginForm);
        }
    }
}
