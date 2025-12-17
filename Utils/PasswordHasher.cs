using System.Security.Cryptography;
using System.Text;

namespace MaintenanceApp.Utils
{
    public static class PasswordHasher
    {
        /// <summary>
        /// Génère le hash SHA256 en Base64 d'un mot de passe
        /// </summary>
        public static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }

        /// <summary>
        /// Utilitaire pour générer les hash de mots de passe pour le script SQL
        /// </summary>
        public static void GenerateHashes()
        {
            Console.WriteLine("Hash pour 'admin123': " + HashPassword("admin123"));
            Console.WriteLine("Hash pour 'user123': " + HashPassword("user123"));
        }
    }
}
