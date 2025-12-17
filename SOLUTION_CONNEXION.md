# 🔧 Solution Complète pour le Problème de Connexion

## ⚠️ Problème
Vous ne pouvez pas vous connecter avec `admin` / `admin123`.

## 🔍 Diagnostic

### Étape 1 : Exécuter le script de diagnostic

1. Ouvrez **SQL Server Management Studio (SSMS)**
2. Connectez-vous à votre serveur SQL
3. Ouvrez et exécutez : `Scripts\TestConnection.sql`
4. Ce script va vous dire exactement quel est le problème

### Étape 2 : Résoudre selon le diagnostic

#### ❌ Si le diagnostic dit "Base de données n'existe pas"
→ Exécutez `Scripts\CreateDatabase.sql`

#### ❌ Si le diagnostic dit "Table User n'existe pas"
→ Exécutez `Scripts\CreateDatabase.sql`

#### ❌ Si le diagnostic dit "Aucun utilisateur trouvé"
→ Exécutez `Scripts\CreateUsers.sql`

#### ❌ Si le diagnostic dit "Hash incorrect"
→ Exécutez `Scripts\CreateUsers.sql` (il va supprimer et recréer les utilisateurs)

## ✅ Solution Rapide (Si vous êtes pressé)

Exécutez ces scripts **dans l'ordre** :

1. **`Scripts\CreateDatabase.sql`** (si la base n'existe pas)
2. **`Scripts\CreateUsers.sql`** (pour créer/corriger les utilisateurs)

Puis relancez l'application et connectez-vous avec :
- **Nom d'utilisateur** : `admin`
- **Mot de passe** : `admin123`

## 🔐 Identifiants Corrects

- **Admin** : `admin` / `admin123`
- **User** : `user` / `user123`

## 📋 Vérification Manuelle

Pour vérifier manuellement dans SSMS :

```sql
USE MaintenanceDB;

-- Voir tous les utilisateurs
SELECT Username, Email, Role, IsActive 
FROM [dbo].[User];

-- Vérifier le hash de admin
SELECT Username, PasswordHash, LEN(PasswordHash) AS HashLength
FROM [dbo].[User] 
WHERE Username = 'admin';
```

Le hash pour `admin123` doit être : `jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=`

## 🐛 Dépannage Avancé

### Si les utilisateurs existent mais la connexion échoue toujours :

1. **Vérifiez que la connexion à la base de données fonctionne** :
   - L'application doit afficher "✓ Connecté" au démarrage
   - Si vous voyez "✗ Erreur de connexion", vérifiez que SQL Server est démarré

2. **Vérifiez les permissions** :
   ```sql
   USE MaintenanceDB;
   SELECT * FROM sys.database_principals WHERE name IN ('maint_app', 'BUILTIN\Users');
   ```

3. **Testez directement dans SQL** :
   ```sql
   USE MaintenanceDB;
   SELECT * FROM [dbo].[User] WHERE Username = 'admin';
   ```
   Si cette requête ne retourne rien, les utilisateurs n'existent pas.

## 📝 Scripts Disponibles

- **`CreateDatabase.sql`** : Crée la base de données et toutes les tables
- **`CreateUsers.sql`** : Crée/met à jour les utilisateurs avec les bons hash
- **`FixPasswordHashes.sql`** : Alternative à CreateUsers.sql
- **`TestConnection.sql`** : Script de diagnostic complet

## ⚡ Solution Express

Si vous voulez une solution rapide, exécutez simplement :

```sql
USE MaintenanceDB;
GO

-- Supprimer et recréer admin
DELETE FROM [dbo].[User] WHERE Username = 'admin';
INSERT INTO [dbo].[User] (Username, PasswordHash, Email, Role, IsActive, CreatedAt)
VALUES ('admin', 'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=', 'admin@maintenanceapp.com', 'Admin', 1, GETDATE());
GO
```

Puis testez la connexion avec `admin` / `admin123`.
