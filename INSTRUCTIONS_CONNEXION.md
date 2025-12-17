# Instructions pour Résoudre le Problème de Connexion

## Problème
Vous ne pouvez pas vous connecter avec `admin` / `admin123`.

## Solutions

### Solution 1 : Exécuter le script CreateUsers.sql (RECOMMANDÉ)

1. Ouvrez **SQL Server Management Studio (SSMS)**
2. Connectez-vous à votre serveur SQL Server
3. Ouvrez le fichier `Scripts\CreateUsers.sql`
4. Exécutez le script (F5)
5. Vérifiez que les utilisateurs sont créés
6. Relancez l'application et essayez de vous connecter

### Solution 2 : Vérifier que la base de données existe

Si la base de données `MaintenanceDB` n'existe pas :

1. Exécutez d'abord `Scripts\CreateDatabase.sql`
2. Puis exécutez `Scripts\CreateUsers.sql`

### Solution 3 : Vérifier manuellement dans SQL

Exécutez cette requête pour voir les utilisateurs existants :

```sql
USE MaintenanceDB;
SELECT Username, Email, Role, IsActive, LEN(PasswordHash) as HashLength
FROM [dbo].[User];
```

Si aucun utilisateur n'existe, exécutez `Scripts\CreateUsers.sql`.

### Solution 4 : Vérifier le hash du mot de passe

Si les utilisateurs existent mais que la connexion échoue, vérifiez le hash :

```sql
USE MaintenanceDB;
SELECT Username, PasswordHash 
FROM [dbo].[User] 
WHERE Username = 'admin';
```

Le hash pour `admin123` doit être : `jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=`

Si le hash est différent, exécutez `Scripts\CreateUsers.sql` pour le corriger.

## Identifiants Corrects

- **Admin** : `admin` / `admin123`
- **User** : `user` / `user123`

## Vérification Rapide

Pour tester rapidement si les utilisateurs existent :

```sql
USE MaintenanceDB;
-- Vérifier l'existence des utilisateurs
IF EXISTS (SELECT * FROM [dbo].[User] WHERE Username = 'admin')
    PRINT 'Utilisateur admin existe';
ELSE
    PRINT 'Utilisateur admin N''EXISTE PAS - Exécutez CreateUsers.sql';

IF EXISTS (SELECT * FROM [dbo].[User] WHERE Username = 'user')
    PRINT 'Utilisateur user existe';
ELSE
    PRINT 'Utilisateur user N''EXISTE PAS - Exécutez CreateUsers.sql';
```

## Dépannage

### Erreur : "La table User n'existe pas"
→ Exécutez d'abord `Scripts\CreateDatabase.sql`

### Erreur : "Impossible de se connecter à la base de données"
→ Vérifiez que SQL Server est démarré et que la base de données existe

### Erreur : "Nom d'utilisateur ou mot de passe incorrect"
→ Exécutez `Scripts\CreateUsers.sql` pour créer/mettre à jour les utilisateurs avec les bons hash
