using MaintenanceApp.Models;
using MaintenanceApp.Data;
using System.Security.Cryptography;
using System.Text;

namespace MaintenanceApp.Services
{
    public class AuthService
    {
        private readonly UserRepository _userRepository = new UserRepository();
        private User? _currentUser;
        
        // Singleton pour partager l'état de connexion
        private static AuthService? _instance;
        public static AuthService Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new AuthService();
                }
                return _instance;
            }
        }
        
        private AuthService() { }

        public User? CurrentUser => _currentUser;
        public bool IsAuthenticated => _currentUser != null && _currentUser.IsActive;
        public bool IsAdmin => _currentUser?.Role == "Admin";

        public (bool Success, string? ErrorMessage) Login(string username, string password)
        {
            var user = _userRepository.GetByUsername(username);
            
            if (user == null)
            {
                return (false, "Nom d'utilisateur ou mot de passe incorrect.");
            }

            if (!user.IsActive)
            {
                return (false, "Ce compte utilisateur est désactivé.");
            }

            if (!VerifyPassword(password, user.PasswordHash))
            {
                return (false, "Nom d'utilisateur ou mot de passe incorrect.");
            }

            _currentUser = user;
            _userRepository.UpdateLastLogin(user.Id);
            
            return (true, null);
        }

        public void Logout()
        {
            _currentUser = null;
        }

        public (bool Success, string? ErrorMessage) Register(string username, string password, string email, string role = "User")
        {
            if (_userRepository.GetByUsername(username) != null)
            {
                return (false, "Ce nom d'utilisateur existe déjà.");
            }

            var user = new User
            {
                Username = username,
                PasswordHash = HashPassword(password),
                Email = email,
                Role = role,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            try
            {
                _userRepository.Add(user);
                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, $"Erreur lors de la création du compte : {ex.Message}");
            }
        }

        public bool HasPermission(string requiredRole)
        {
            if (!IsAuthenticated)
                return false;

            if (requiredRole == "Admin")
                return IsAdmin;

            return true; // User role can access User-level resources
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }

        private bool VerifyPassword(string password, string hash)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(hash))
                return false;
                
            var passwordHash = HashPassword(password);
            
            // Comparaison avec trim pour éviter les problèmes d'espaces
            var trimmedPasswordHash = passwordHash.Trim();
            var trimmedHash = hash.Trim();
            
            return trimmedPasswordHash == trimmedHash;
        }
    }
}
