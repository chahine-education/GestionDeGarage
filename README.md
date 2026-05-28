# GestionDeGarage

Projet .NET 8.0 - TP1 Gestion de Garage

## Structure du Projet

```
GestionDeGarage/
├── GestionDeGarage.sln
├── BLL/                        # Business Logic Layer (Class Library)
│   ├── BLL.csproj
│   ├── Automobile.cs           # Classe abstraite de base
│   ├── Voiture.cs              # Hérite de Automobile
│   ├── Moto.cs                 # Hérite de Automobile
│   └── Garage.cs               # Classe de gestion du garage
└── GUI/                        # Interface utilisateur (Console App)
    ├── GUI.csproj
    └── Program.cs              # Menu principal interactif
```

## Diagramme de Classes

### Automobile (abstract)
- **Champs** : `annee`, `immatriculation`
- **Propriétés** : `Annee`, `Immatriculation`
- **Méthodes** : `afficher()` (abstract), `ToString()`

### Voiture : Automobile
- **Champs** : `couleur`, `marque`, `typeV`
- **Propriétés** : `Couleur`, `Marque`, `TypeV`
- **Méthodes** : `afficher()`, `ToString()`

### Moto : Automobile
- **Champs** : `cylindre`, `vitesseMax`
- **Propriétés** : `Cylindre`, `VitesseMax`
- **Méthodes** : `afficher()`, `ToString()`

### Garage
- **Champs** : `adresse`, `autos` (List)
- **Propriétés** : `Adresse`
- **Méthodes** : `addAuto()`, `afficherAutomobiles()`, `deleteAuto()`, `getAuto()`, `getIndexAuto()`, `updateAuto()`

## Prérequis

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Compilation et Exécution

```bash
# Cloner le repo
git clone https://github.com/<votre-user>/GestionDeGarage.git
cd GestionDeGarage

# Compiler
dotnet build GestionDeGarage.sln

# Lancer l'application
dotnet run --project GUI/GUI.csproj
```

## Fonctionnalités

- ✅ Ajouter une **Voiture** (immatriculation, année, couleur, marque, type)
- ✅ Ajouter une **Moto** (immatriculation, année, cylindre, vitesse max)
- ✅ **Afficher** tous les véhicules du garage
- ✅ **Supprimer** un véhicule par index
- ✅ **Caractéristiques** détaillées d'un véhicule sélectionné

## Exemple d'utilisation

```
╔═══════════════════════════════════╗
║         MON GARAGE                ║
╠═══════════════════════════════════╣
║  1. Ajouter une Voiture           ║
║  2. Ajouter une Moto              ║
║  3. Afficher tous les véhicules   ║
║  4. Supprimer un véhicule         ║
║  5. Caractéristiques d'un véhicule║
║  0. Quitter                       ║
╚═══════════════════════════════════╝
```
