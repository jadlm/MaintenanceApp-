# Application de Gestion de Maintenance

Application Windows Forms en C# (.NET 10.0) pour la gestion de maintenance d'équipements.

## Fonctionnalités Implémentées

### 1. Architecture MVC/OOP ✅
- **Models** : Equipement, Maintenance, Technicien, User
- **Views** : Forms (EquipementForm, MaintenanceForm, TechnicienForm)
- **Controllers** : EquipementController, MaintenanceController, TechnicienController, AuthController
- **Services** : Services métier pour chaque entité
- **Repositories** : Accès aux données avec pattern Repository
- **Validators** : Validation des données avant traitement

### 2. Multi-langues ✅
- Support français (fr-FR) et anglais (en-US)
- Fichiers de ressources : `Resources.fr-FR.resx` et `Resources.en-US.resx`
- Service de localisation : `LocalizationService`
- Changement de langue dynamique

### 3. Validation de données ✅
- **EquipementValidator** : Validation des équipements
- **MaintenanceValidator** : Validation des maintenances
- **TechnicienValidator** : Validation des techniciens
- Validation avant chaque opération CRUD
- Messages d'erreur détaillés

### 4. Connexion sécurisée ✅
- Authentification SQL Server avec utilisateur dédié (`maint_app`)
- Fallback sur authentification Windows
- Gestion automatique de la connexion
- Pas de connexion en tant que root/sa

### 5. Système d'authentification avec rôles ✅
- **User Model** : Modèle utilisateur avec rôles
- **AuthService** : Service d'authentification
- **AuthController** : Contrôleur d'authentification
- Rôles : Admin et User
- Hashage des mots de passe (SHA256)
- Gestion des sessions utilisateur

**Utilisateurs par défaut :**
- `admin` / `admin123` (Admin)
- `user` / `user123` (User)

### 6. Contraintes de base de données ✅
- **CHECK Constraints** : Validation des valeurs
- **UNIQUE Constraints** : Codes, matricules, usernames uniques
- **NOT NULL Constraints** : Champs obligatoires
- **FOREIGN KEY Constraints** : Intégrité référentielle
- **Indexes** : Optimisation des requêtes

### 7. Génération PDF ✅
- **PdfService** : Service de génération PDF
- Génération de rapports de maintenance
- Génération de rapports d'équipements
- Utilisation de iTextSharp

### 8. Graphiques de synthèse ✅
- **ChartService** : Service de génération de graphiques
- **Histogramme** : Maintenances par type, équipements par statut
- **Secteur (Pie Chart)** : Répartition des maintenances par statut
- **Courbe (Line Chart)** : Évolution des coûts dans le temps
- Utilisation de System.Windows.Forms.DataVisualization

### 9. Procédures stockées ✅
- **StoredProcedureRepository** : Appel des procédures stockées
- `sp_GetMaintenanceStatistics` : Statistiques de maintenance
- `sp_GetMaintenancesByEquipement` : Maintenances par équipement
- `sp_GetMaintenancesByTechnicien` : Maintenances par technicien
- `sp_GetEquipementsNeedingMaintenance` : Équipements nécessitant maintenance
- `sp_GetMaintenanceCostByPeriod` : Coûts par période

### 10. Triggers ✅
- **trg_UpdateEquipementStatusOnMaintenance** : Mise à jour automatique du statut équipement
- **trg_MaintenanceAudit** : Audit des modifications de maintenance
- **trg_ValidateMaintenanceDates** : Validation des dates
- **trg_UpdateEquipementMaintenanceCost** : Calcul automatique des coûts

### 11. Envoi d'Email ✅
- **EmailService** : Service d'envoi d'email
- Configuration SMTP
- Notification de maintenance planifiée
- Notification de maintenance terminée
- Support HTML

### 12. Import/Export XML ✅
- **XmlService** : Service d'import/export XML
- Export équipements vers XML
- Import équipements depuis XML
- Export maintenances vers XML
- Import maintenances depuis XML

### 13. Transactions ✅
- **TransactionManager** : Gestionnaire de transactions
- Transactions dans tous les contrôleurs
- Rollback automatique en cas d'erreur
- Commit après succès

## Structure du Projet

```
MaintenanceApp/
├── Controllers/          # Contrôleurs MVC
│   ├── AuthController.cs
│   ├── EquipementController.cs
│   ├── MaintenanceController.cs
│   └── TechnicienController.cs
├── Data/                 # Accès aux données
│   ├── Database.cs
│   ├── EquipementRepository.cs
│   ├── MaintenanceRepository.cs
│   ├── TechnicienRepository.cs
│   ├── UserRepository.cs
│   ├── StoredProcedureRepository.cs
│   └── TransactionManager.cs
├── Models/               # Modèles de données
│   ├── Equipement.cs
│   ├── Maintenance.cs
│   ├── Technicien.cs
│   └── User.cs
├── Services/             # Services métier
│   ├── AuthService.cs
│   ├── ChartService.cs
│   ├── EmailService.cs
│   ├── EquipementService.cs
│   ├── LocalizationService.cs
│   ├── MaintenanceService.cs
│   ├── PdfService.cs
│   ├── TechnicienService.cs
│   └── XmlService.cs
├── Validators/           # Validateurs
│   ├── EquipementValidator.cs
│   ├── MaintenanceValidator.cs
│   └── TechnicienValidator.cs
├── Resources/            # Ressources multilingues
│   ├── Resources.fr-FR.resx
│   └── Resources.en-US.resx
├── Scripts/              # Scripts SQL
│   ├── CreateDatabase.sql
│   ├── StoredProcedures.sql
│   └── Triggers.sql
└── Forms/                # Interfaces utilisateur
    ├── EquipementForm.cs
    ├── MaintenanceForm.cs
    └── TechnicienForm.cs
```

## Installation

1. **Prérequis**
   - .NET 10.0 SDK
   - SQL Server Express ou supérieur
   - Visual Studio 2022 ou Visual Studio Code

2. **Base de données**
   ```sql
   -- Exécuter dans l'ordre :
   -- 1. CreateDatabase.sql
   -- 2. StoredProcedures.sql
   -- 3. Triggers.sql
   ```

3. **Configuration**
   - Modifier la chaîne de connexion dans `Database.cs` si nécessaire
   - Configurer les paramètres SMTP dans `EmailService.cs` si vous souhaitez utiliser l'envoi d'email

4. **Restaurer les packages NuGet**
   ```bash
   dotnet restore
   ```

5. **Compiler et exécuter**
   ```bash
   dotnet build
   dotnet run
   ```

## Utilisation

### Authentification
- Connectez-vous avec `admin` / `admin123` pour accéder à toutes les fonctionnalités
- Connectez-vous avec `user` / `user123` pour un accès utilisateur standard

### Fonctionnalités principales
- **Gestion des équipements** : Ajouter, modifier, supprimer des équipements
- **Gestion des maintenances** : Planifier et suivre les maintenances
- **Gestion des techniciens** : Gérer les techniciens assignés aux maintenances
- **Rapports PDF** : Générer des rapports PDF des équipements et maintenances
- **Graphiques** : Visualiser les statistiques avec des graphiques
- **Import/Export XML** : Importer/exporter les données en XML
- **Multi-langues** : Changer la langue de l'interface

## Technologies Utilisées

- **.NET 10.0** : Framework principal
- **Windows Forms** : Interface utilisateur
- **SQL Server** : Base de données
- **iTextSharp** : Génération PDF
- **System.Windows.Forms.DataVisualization** : Graphiques
- **Microsoft.Data.SqlClient** : Accès aux données SQL Server

## Notes

- Les mots de passe sont hashés avec SHA256
- Les transactions garantissent l'intégrité des données
- Les triggers maintiennent automatiquement la cohérence des données
- Les contraintes de base de données empêchent les données invalides
- Les validations côté application fournissent un feedback immédiat

## Auteur

Application développée selon les spécifications demandées.
