# Correction des Hash de Mots de Passe

## Problème
Les hash de mots de passe dans le script SQL doivent correspondre exactement à ceux générés par `AuthService.HashPassword()` qui utilise SHA256 + Base64.

## Hash Corrects

### admin123
- Hash Base64: `jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=`
- ✅ Déjà correct dans le script

### user123  
- Hash Base64: `CgQblkLKpKMbrDVn4Lbm/ZEAeH2yq0M9lvbdF4q/zpA=`
- ❌ Ancien hash (hex): `0a041b9462caa4a31bac3567e0b6e6fd9100787db2ab433d96f6d178cabfce90`
- ✅ Nouveau hash (Base64): `CgQblkLKpKMbrDVn4Lbm/ZEAeH2yq0M9lvbdF4q/zpA=`

## Vérification

Pour vérifier les hash, utilisez cette méthode C# :

```csharp
using System.Security.Cryptography;
using System.Text;

string HashPassword(string password)
{
    using var sha256 = SHA256.Create();
    var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
    return Convert.ToBase64String(hashedBytes);
}

Console.WriteLine(HashPassword("admin123")); // jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=
Console.WriteLine(HashPassword("user123"));  // CgQblkLKpKMbrDVn4Lbm/ZEAeH2yq0M9lvbdF4q/zpA=
```

## Action Requise

1. Exécutez le script `CreateDatabase.sql` mis à jour
2. OU supprimez les utilisateurs existants et réinsérez-les avec les nouveaux hash :

```sql
-- Supprimer les anciens utilisateurs
DELETE FROM [dbo].[User] WHERE Username IN ('admin', 'user');

-- Réinsérer avec les bons hash
INSERT INTO [dbo].[User] (Username, PasswordHash, Email, Role, IsActive, CreatedAt)
VALUES 
    ('admin', 'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=', 'admin@maintenanceapp.com', 'Admin', 1, GETDATE()),
    ('user', 'CgQblkLKpKMbrDVn4Lbm/ZEAeH2yq0M9lvbdF4q/zpA=', 'user@maintenanceapp.com', 'User', 1, GETDATE());
```
