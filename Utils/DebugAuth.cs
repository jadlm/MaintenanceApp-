using System;
using System.Security.Cryptography;
using System.Text;
using MaintenanceApp.Data;
using MaintenanceApp.Models;

namespace MaintenanceApp.Utils
{
    public static class DebugAuth
    {
        /// <summary>
        /// Teste la connexion et l'authentification pour déboguer
        /// </summary>
        public static string TestAuthentication(string username, string password)
        {
            var result = new System.Text.StringBuilder();
            result.AppendLine("=== TEST D'AUTHENTIFICATION ===");
            result.AppendLine();

            try
            {
                // 1. Test de connexion à la base de données
                result.AppendLine("1. Test de connexion à la base de données:");
                var db = new Database();
                if (db.TestConnection(out string? errorMsg))
                {
                    result.AppendLine("   ✓ Connexion OK");
                }
                else
                {
                    result.AppendLine($"   ✗ Erreur de connexion: {errorMsg}");
                    return result.ToString();
                }
                result.AppendLine();

                // 2. Récupérer l'utilisateur
                result.AppendLine($"2. Recherche de l'utilisateur '{username}':");
                var userRepo = new UserRepository();
                var user = userRepo.GetByUsername(username);
                
                if (user == null)
                {
                    result.AppendLine("   ✗ Utilisateur non trouvé dans la base de données");
                    result.AppendLine("   → Vérifiez que l'utilisateur existe avec cette requête SQL:");
                    result.AppendLine($"     SELECT * FROM [User] WHERE Username = '{username}';");
                    return result.ToString();
                }
                
                result.AppendLine($"   ✓ Utilisateur trouvé: {user.Username}");
                result.AppendLine($"   - Email: {user.Email}");
                result.AppendLine($"   - Role: {user.Role}");
                result.AppendLine($"   - IsActive: {user.IsActive}");
                result.AppendLine($"   - Hash stocké (longueur): {user.PasswordHash.Length} caractères");
                result.AppendLine($"   - Hash stocké (début): {user.PasswordHash.Substring(0, Math.Min(20, user.PasswordHash.Length))}...");
                result.AppendLine();

                // 3. Calculer le hash du mot de passe saisi
                result.AppendLine($"3. Calcul du hash pour le mot de passe saisi:");
                var passwordHash = HashPassword(password);
                result.AppendLine($"   - Hash calculé (longueur): {passwordHash.Length} caractères");
                result.AppendLine($"   - Hash calculé (début): {passwordHash.Substring(0, Math.Min(20, passwordHash.Length))}...");
                result.AppendLine($"   - Hash calculé (complet): {passwordHash}");
                result.AppendLine();

                // 4. Comparer les hash
                result.AppendLine("4. Comparaison des hash:");
                result.AppendLine($"   - Hash stocké:    {user.PasswordHash}");
                result.AppendLine($"   - Hash calculé:   {passwordHash}");
                
                var trimmedStored = user.PasswordHash.Trim();
                var trimmedCalculated = passwordHash.Trim();
                
                if (trimmedStored == trimmedCalculated)
                {
                    result.AppendLine("   ✓ Les hash correspondent !");
                    result.AppendLine();
                    result.AppendLine("   → Le problème ne vient PAS du hash.");
                    result.AppendLine("   → Vérifiez le code d'authentification.");
                }
                else
                {
                    result.AppendLine("   ✗ Les hash NE correspondent PAS !");
                    result.AppendLine();
                    result.AppendLine("   → Le problème vient du hash.");
                    result.AppendLine("   → Exécutez CreateUsers.sql pour corriger.");
                }
            }
            catch (Exception ex)
            {
                result.AppendLine($"ERREUR: {ex.Message}");
                result.AppendLine($"Stack trace: {ex.StackTrace}");
            }

            return result.ToString();
        }

        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }
}
