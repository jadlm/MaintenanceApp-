using MaintenanceApp.Services;

namespace MaintenanceApp.Controllers
{
    public class AuthController
    {
        private readonly AuthService _authService;

        public AuthController()
        {
            _authService = AuthService.Instance;
        }

        public (bool Success, string? ErrorMessage) Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return (false, "Le nom d'utilisateur est requis.");
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                return (false, "Le mot de passe est requis.");
            }

            return _authService.Login(username, password);
        }

        public void Logout()
        {
            _authService.Logout();
        }

        public (bool Success, string? ErrorMessage) Register(string username, string password, string email, string role = "User")
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return (false, "Le nom d'utilisateur est requis.");
            }

            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            {
                return (false, "Le mot de passe doit contenir au moins 6 caractères.");
            }

            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            {
                return (false, "Une adresse email valide est requise.");
            }

            if (role != "Admin" && role != "User")
            {
                return (false, "Le rôle doit être 'Admin' ou 'User'.");
            }

            return _authService.Register(username, password, email, role);
        }

        public bool IsAuthenticated => _authService.IsAuthenticated;
        public bool IsAdmin => _authService.IsAdmin;
        public Models.User? CurrentUser => _authService.CurrentUser;
    }
}
