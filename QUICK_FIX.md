# Solution Rapide - Problème de Connexion

## ⚠️ Problème
Vous ne pouvez pas vous connecter avec `admin` / `admin123`.

## ✅ Solution en 3 étapes

### Étape 1 : Ouvrir SQL Server Management Studio
1. Lancez **SQL Server Management Studio (SSMS)**
2. Connectez-vous à votre serveur : `DESKTOP-FCTAV1S\SQLEXPRESS`

### Étape 2 : Exécuter le script
1. Ouvrez le fichier : `Scripts\CreateUsers.sql`
2. Cliquez sur **Exécuter** (F5) ou le bouton ▶️
3. Vérifiez qu'il affiche "Utilisateurs créés avec succès!"

### Étape 3 : Tester la connexion
1. Relancez votre application
2. Connectez-vous avec :
   - **Nom d'utilisateur** : `admin`
   - **Mot de passe** : `admin123`

## 🔍 Vérification Rapide

Si vous voulez vérifier que les utilisateurs existent, exécutez ceci dans SSMS :

```sql
USE MaintenanceDB;
SELECT Username, Role, IsActive FROM [dbo].[User];
```

Vous devriez voir :
- `admin` (Admin)
- `user` (User)

## ❌ Si ça ne fonctionne toujours pas

1. **Vérifiez que la base de données existe** :
   ```sql
   SELECT name FROM sys.databases WHERE name = 'MaintenanceDB';
   ```
   Si rien ne s'affiche, exécutez d'abord `Scripts\CreateDatabase.sql`

2. **Vérifiez que la table User existe** :
   ```sql
   USE MaintenanceDB;
   SELECT * FROM sys.tables WHERE name = 'User';
   ```
   Si rien ne s'affiche, exécutez `Scripts\CreateDatabase.sql`

3. **Supprimez et recréez les utilisateurs** :
   ```sql
   USE MaintenanceDB;
   DELETE FROM [dbo].[User] WHERE Username IN ('admin', 'user');
   ```
   Puis exécutez `Scripts\CreateUsers.sql`

## 📝 Identifiants

- **Admin** : `admin` / `admin123`
- **User** : `user` / `user123`
