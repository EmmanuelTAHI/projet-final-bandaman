# 🎓 Système de Gestion Universitaire

Un système complet de gestion des activités universitaires développé avec ASP.NET Core MVC et MySQL.

## 🚀 Fonctionnalités

### 📚 Modules Principaux
- ✅ **Gestion des Inscriptions et Réinscriptions**
- ✅ **Gestion des Règlements de Scolarité**
- ✅ **Gestion de la Planification des Enseignements**
- ✅ **Gestion du Suivi de Réalisation des Cours**
- ✅ **Gestion des Absences d'Étudiants**
- ✅ **Gestion des Honoraires d'Enseignants**
- ✅ **Gestion des Évaluations et Bilans Académiques**
- ✅ **Gestion des Soutenances**

### 🎨 Interface Utilisateur
- Design moderne et responsive avec Bootstrap 5
- Icônes Font Awesome
- Animations CSS fluides
- Navigation intuitive par menus déroulants
- Thème avec dégradés et ombres

## 🛠️ Technologies Utilisées

- **Backend**: ASP.NET Core 8.0 MVC
- **Base de données**: MySQL
- **ORM**: Entity Framework Core
- **Frontend**: Bootstrap 5, Font Awesome, CSS3
- **Architecture**: MVC Pattern

## 📋 Prérequis

- .NET 8.0 SDK
- MySQL Server
- Visual Studio 2022 ou VS Code

## 🗄️ Configuration de la Base de Données

### 1. Création de la Base de Données

Exécutez le script SQL fourni dans le fichier `database_creation.sql` :

```sql
-- Création de la base de données
CREATE DATABASE IF NOT EXISTS `pySeance7TAHI` 
CHARACTER SET utf8mb4 
COLLATE utf8mb4_unicode_ci;
```

### 2. Tables Créées

Le système inclut les tables suivantes :

- **Categories** - Catégories d'utilisateurs
- **Utilisateurs** - Gestion des utilisateurs
- **Filieres** - Filières d'enseignement
- **ClassesNiveau** - Classes et niveaux
- **Etudiants** - Informations des étudiants
- **Enseignants** - Informations des enseignants
- **Matieres** - Matières d'enseignement
- **Inscriptions** - Inscriptions des étudiants
- **Paiements** - Paiements de scolarité
- **Cours** - Planification des cours
- **Absences** - Gestion des absences
- **Honoraires** - Honoraires des enseignants
- **Evaluations** - Notes et évaluations
- **Soutenances** - Gestion des soutenances

### 3. Configuration de la Chaîne de Connexion

Modifiez le fichier `appsettings.json` :

```json
{
  "ConnectionStrings": {
    "DefaultConnexion": "server=localhost;database=pySeance7TAHI;uid=root;pwd=VOTRE_MOT_DE_PASSE;AllowZeroDateTime=True"
  }
}
```

## 🚀 Installation et Exécution

### 1. Cloner le Projet
```bash
git clone [URL_DU_REPO]
cd pySeance7TAHI
```

### 2. Restaurer les Packages
```bash
dotnet restore
```

### 3. Créer les Migrations (Optionnel)
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 4. Exécuter l'Application
```bash
dotnet run
```

L'application sera accessible à l'adresse : `https://localhost:5001`

## 📁 Structure du Projet

```
pySeance7TAHI/
├── Controllers/          # Contrôleurs MVC
│   ├── EnseignantController.cs
│   ├── EtudiantController.cs
│   ├── CoursController.cs
│   └── ...
├── Models/              # Modèles de données
│   ├── Enseignant.cs
│   ├── Etudiant.cs
│   ├── Cours.cs
│   └── ...
├── Views/               # Vues Razor
│   ├── Enseignant/
│   ├── Etudiant/
│   ├── Cours/
│   └── ...
├── Data/                # Contexte Entity Framework
│   └── ApplicationDbContext.cs
├── wwwroot/             # Fichiers statiques
│   ├── css/
│   ├── js/
│   └── lib/
└── database_creation.sql # Script de création de la BD
```

## 🎯 Utilisation

### Navigation
- **Accueil** : Vue d'ensemble du système
- **Étudiants** : Gestion complète des étudiants
- **Enseignants** : Gestion des enseignants et cours
- **Académique** : Filières, classes et matières
- **Administration** : Utilisateurs et catégories

### Fonctionnalités Clés
1. **Inscription d'étudiants** avec gestion des paiements
2. **Planification des cours** avec suivi de réalisation
3. **Gestion des absences** avec justifications
4. **Saisie des notes** et évaluations
5. **Organisation des soutenances** avec jury
6. **Calcul automatique des honoraires**

## 🎨 Personnalisation

### Couleurs et Thème
Le fichier `wwwroot/css/site.css` contient toutes les variables CSS personnalisables :

```css
:root {
    --primary-color: #2c3e50;
    --secondary-color: #3498db;
    --gradient-primary: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
    /* ... autres variables */
}
```

### Ajout de Nouvelles Fonctionnalités
1. Créer le modèle dans `Models/`
2. Ajouter le DbSet dans `ApplicationDbContext.cs`
3. Créer le contrôleur dans `Controllers/`
4. Créer les vues dans `Views/[NomControleur]/`
5. Mettre à jour la navigation dans `_Layout.cshtml`

## 🔧 Développement

### Commandes Utiles
```bash
# Créer une nouvelle migration
dotnet ef migrations add NomMigration

# Appliquer les migrations
dotnet ef database update

# Supprimer la dernière migration
dotnet ef migrations remove

# Générer le script SQL
dotnet ef migrations script
```

### Structure des Contrôleurs
Chaque contrôleur suit le pattern CRUD standard :
- `Index()` - Liste des éléments
- `Details(id)` - Détails d'un élément
- `Create()` - Formulaire de création
- `Create(model)` - Traitement de la création
- `Edit(id)` - Formulaire de modification
- `Edit(id, model)` - Traitement de la modification
- `Delete(id)` - Confirmation de suppression
- `DeleteConfirmed(id)` - Traitement de la suppression

## 📊 Base de Données

### Relations Principales
- **Etudiant** → **Inscription** → **Paiement**
- **Enseignant** → **Cours** → **Absence**
- **Matiere** → **Cours** → **Evaluation**
- **ClasseNiveau** → **Etudiant**, **Cours**, **Matiere**
- **Filiere** → **ClasseNiveau**

### Contraintes d'Intégrité
- Clés étrangères avec CASCADE et RESTRICT
- Index sur les colonnes fréquemment utilisées
- Contraintes de validation au niveau base de données

## 🚀 Déploiement

### Production
1. Configurer la chaîne de connexion pour la base de données de production
2. Exécuter les migrations sur la base de production
3. Publier l'application :
   ```bash
   dotnet publish -c Release -o ./publish
   ```

### Docker (Optionnel)
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0
COPY ./publish /app
WORKDIR /app
EXPOSE 80
ENTRYPOINT ["dotnet", "pySeance7TAHI.dll"]
```

## 📝 Licence

Ce projet est développé dans le cadre d'un projet académique.

## 👥 Support

Pour toute question ou problème :
1. Vérifiez la configuration de la base de données
2. Consultez les logs de l'application
3. Vérifiez que tous les packages NuGet sont installés

---

**Développé avec ❤️ pour la gestion universitaire moderne**
