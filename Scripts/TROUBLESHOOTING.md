# Guide de dépannage - Problèmes de connexion SQL Server

## Erreur SQL 233 : "Il n'y a pas de processus à l'autre extrémité du canal"

Cette erreur (SQL Error 233) indique que la connexion au serveur a été établie mais qu'une erreur s'est produite pendant le processus d'authentification. C'est souvent lié au protocole de mémoire partagée (Shared Memory).

## Solutions

### 1. Vérifier que SQL Server est démarré

**Méthode 1 : Via les Services Windows**
1. Appuyez sur `Windows + R`
2. Tapez `services.msc` et appuyez sur Entrée
3. Recherchez `SQL Server (SQLEXPRESS)`
4. Si l'état est "Arrêté", cliquez droit → Démarrer
5. Vérifiez aussi que `SQL Server Browser` est démarré

**Méthode 2 : Via PowerShell (en tant qu'administrateur)**
```powershell
Get-Service -Name "MSSQL$SQLEXPRESS"
Start-Service -Name "MSSQL$SQLEXPRESS"
```

### 2. Vérifier le nom du serveur

Le nom du serveur dans la chaîne de connexion est : `DESKTOP-FCTAV1S\SQLEXPRESS`

Pour vérifier votre nom de serveur :
```sql
SELECT @@SERVERNAME;
```

Si votre nom de serveur est différent, modifiez la chaîne de connexion dans :
- `Form1.cs` (ligne 38)
- `Data\Database.cs` (ligne 8)

### 3. Activer l'authentification SQL Server

1. Ouvrez **SQL Server Management Studio (SSMS)**
2. Connectez-vous avec l'authentification Windows
3. Clic droit sur le serveur → **Propriétés**
4. Onglet **Sécurité**
5. Cochez **Mode d'authentification SQL Server et Windows**
6. Cliquez sur **OK** et redémarrez SQL Server

### 4. Créer la base de données et l'utilisateur

Exécutez le script `CreateDatabase.sql` dans SSMS :

1. Ouvrez SSMS
2. Connectez-vous au serveur
3. Ouvrez le fichier `Scripts\CreateDatabase.sql`
4. Exécutez le script (F5)

### 5. Vérifier les protocoles SQL Server (IMPORTANT pour erreur 233)

1. Ouvrez **SQL Server Configuration Manager**
2. Développez **Configuration du réseau SQL Server**
3. Cliquez sur **Protocoles pour SQLEXPRESS**
4. Assurez-vous que **TCP/IP** est **Activé** (prioritaire)
5. Clic droit sur **TCP/IP** → **Propriétés**
6. Onglet **Adresses IP** → Défilez jusqu'à **IPAll**
7. Vérifiez que **Port TCP** est défini (généralement 1433 ou dynamique)
8. Si le port est dynamique, notez le numéro de port
9. Redémarrez SQL Server

**Alternative : Forcer TCP/IP dans la chaîne de connexion**

Si le problème persiste, modifiez la chaîne de connexion pour utiliser TCP/IP explicitement :

Dans `Database.cs` et `Form1.cs`, remplacez :
```csharp
"Server=DESKTOP-FCTAV1S\\SQLEXPRESS;..."
```

Par (si le port est 1433) :
```csharp
"Server=tcp:DESKTOP-FCTAV1S\\SQLEXPRESS,1433;..."
```

Ou si le port est différent (vérifiez dans SQL Server Configuration Manager) :
```csharp
"Server=tcp:DESKTOP-FCTAV1S\\SQLEXPRESS,[PORT];..."
```

### 6. Alternative : Utiliser l'authentification Windows

Si vous avez des problèmes avec l'authentification SQL, vous pouvez utiliser l'authentification Windows :

**Dans Database.cs :**
```csharp
private readonly string _cs = "Server=DESKTOP-FCTAV1S\\SQLEXPRESS;Database=MaintenanceDB;Integrated Security=True;TrustServerCertificate=True;";
```

**Dans Form1.cs :**
```csharp
"Server=DESKTOP-FCTAV1S\\SQLEXPRESS;Database=MaintenanceDB;Integrated Security=True;TrustServerCertificate=True;"
```

## Vérification rapide

Pour tester la connexion rapidement, utilisez cette commande PowerShell :

```powershell
Test-NetConnection -ComputerName DESKTOP-FCTAV1S -Port 1433
```

Ou testez avec `sqlcmd` :

```powershell
sqlcmd -S DESKTOP-FCTAV1S\SQLEXPRESS -U maint_app -P "MotDePasseFort#2025" -Q "SELECT @@VERSION"
```

## Contact

Si le problème persiste, vérifiez :
- Les logs SQL Server dans `C:\Program Files\Microsoft SQL Server\[Version]\MSSQL\Log\`
- Le journal des événements Windows pour les erreurs SQL Server

