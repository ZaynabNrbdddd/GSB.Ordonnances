# GSB.Ordonnances

**Application de gestion des ordonnances médicales** pour le laboratoire pharmaceutique GSB (Galaxy Swiss Bourdin).

Application Windows Forms développée en C# (.NET Framework 4.7.2) avec une base de données MySQL, suivant l'architecture MVC.

---

## Table des matières

1. [Présentation générale](#1-présentation-générale)
2. [L'architecture MVC en détail](#2-larchitecture-mvc-en-détail)
3. [Arborescence du projet](#3-arborescence-du-projet)
4. [La couche d'accès aux données (`DataAccess/`)](#4-la-couche-daccès-aux-données-dataaccess)
5. [Les modèles (`Models/`)](#5-les-modèles-models)
6. [Les contrôleurs (`Controllers/`)](#6-les-contrôleurs-controllers)
7. [Les vues (`Views/`)](#7-les-vues-views)
8. [Les fichiers racine (`Program.cs`)](#8-les-fichiers-racine-programcs)
9. [Sécurité](#9-sécurité)
10. [Les trois patterns d'accès aux données à retenir](#10-les-trois-patterns-daccès-aux-données-à-retenir)
11. [La base de données](#11-la-base-de-données)
12. [Les missions implémentées](#12-les-missions-implémentées)
13. [Prérequis et installation](#13-prérequis-et-installation)

---

## 1. Présentation générale

GSB.Ordonnances est une application de bureau permettant aux **médecins** du laboratoire GSB de :

- **S'authentifier** de manière sécurisée (identifiant RPPS + mot de passe hashé BCrypt)
- **Gérer les patients** : consultation, création, modification, suppression
- **Rechercher des patients** par nom et/ou par allergie
- **Créer des ordonnances** avec plusieurs lignes de prescription (médicament, posologie, durée)
- **Consulter l'historique** des ordonnances d'un patient
- **Visualiser la composition** des médicaments (molécules actives)
- **Analyser les statistiques** de prescription via un tableau de bord

### Stack technique

| Composant | Technologie |
|-----------|-------------|
| Langage | C# (.NET Framework 4.7.2) |
| Interface | Windows Forms (WinForms) |
| Base de données | MySQL 8.x |
| Connecteur BDD | MySql.Data 9.7.0 |
| Hashage mots de passe | BCrypt.Net-Next 4.2.0 |
| IDE | Visual Studio 2022 |

---

## 2. L'architecture MVC en détail

L'application suit le pattern **Modèle-Vue-Contrôleur** pour séparer les responsabilités :

```
┌─────────────────────────────────────────────────────────┐
│                      Program.cs                         │
│              (Point d'entrée de l'application)          │
└──────────────────────┬──────────────────────────────────┘
                       │
        ┌──────────────┼──────────────────┐
        ▼              ▼                  ▼
  ┌──────────┐   ┌──────────────┐   ┌──────────────┐
  │  Views/  │◄──│ Controllers/ │──►│   Models/    │
  │ (IHM)   │   │  (Logique    │   │  (Données)   │
  │ WinForms │   │   métier)    │   │  Classes C#  │
  └──────────┘   └──────┬───────┘   └──────────────┘
                        │
                  ┌─────▼──────┐
                  │ DataAccess/│
                  │(Connexion  │
                  │   MySQL)   │
                  └────────────┘
```

- **Models/** : classes C# représentant les entités métier (Patient, Medecin, Ordonnance…)
- **Views/** : formulaires WinForms pour l'interface utilisateur
- **Controllers/** : logique métier et requêtes SQL (requêtes paramétrées)
- **DataAccess/** : couche de connexion à la base de données

---

## 3. Arborescence du projet

```
GSB.Ordonnances/
├── GSB.Ordonnances.sln                  # Solution Visual Studio
├── README.md
├── scripts/
│   ├── mission1_molecules.sql           # Script SQL : tables MOLECULE et COMPOSER
│   └── mission3_hashage_mdp.sql         # Documentation du hashage BCrypt
│
└── GSB.Ordonnances/                     # Projet principal
    ├── Program.cs                       # Point d'entrée
    ├── App.config                       # Configuration de l'application
    ├── GSB.Ordonnances.csproj           # Fichier projet
    ├── packages.config                  # Dépendances NuGet
    │
    ├── DataAccess/
    │   └── DbConnexion.cs               # Classe statique de connexion MySQL
    │
    ├── Models/
    │   ├── Personne.cs                  # Classe abstraite (base Patient/Medecin)
    │   ├── Patient.cs                   # Patient avec allergies
    │   ├── Medecin.cs                   # Médecin avec RPPS et spécialité
    │   ├── Medicament.cs                # Médicament avec dosage
    │   ├── Molecule.cs                  # Molécule active
    │   ├── Allergie.cs                  # Allergie
    │   ├── Ordonnance.cs                # Ordonnance avec lignes
    │   ├── LignePrescription.cs         # Ligne de prescription
    │   └── OrdonnanceResume.cs          # DTO pour l'affichage historique
    │
    ├── Controllers/
    │   ├── MedecinController.cs         # Authentification + gestion médecins
    │   ├── PatientController.cs         # CRUD patients + recherche
    │   ├── OrdonnanceController.cs      # Enregistrement + statistiques
    │   ├── MedicamentController.cs      # Liste médicaments + molécules
    │   └── AllergieController.cs        # Liste des allergies
    │
    └── Views/
        ├── LoginForm.cs                 # Écran de connexion
        ├── PatientListForm.cs           # Liste des patients (écran principal)
        ├── PatientDetailForm.cs         # Fiche détaillée d'un patient
        ├── PatientEditForm.cs           # Création/modification patient
        ├── OrdonnanceEditForm.cs        # Création d'ordonnance
        ├── OrdonnanceListForm.cs        # Historique ordonnances d'un patient
        ├── MedicamentDetailForm.cs      # Détail composition d'un médicament
        └── TableauBordForm.cs           # Tableau de bord statistiques
```

---

## 4. La couche d'accès aux données (`DataAccess/`)

### `DbConnexion.cs`

Classe **statique** qui centralise la connexion à MySQL. Elle expose une unique méthode `Ouvrir()` qui retourne une connexion ouverte :

```csharp
public static class DbConnexion
{
    private const string CHAINE_CONNEXION =
        "Server=localhost;Port=3306;Database=gsb_ordonnances;Uid=gsb;Pwd=gsbpass;";

    public static MySqlConnection Ouvrir()
    {
        MySqlConnection cnx = new MySqlConnection(CHAINE_CONNEXION);
        cnx.Open();
        return cnx;
    }
}
```

**Pattern d'utilisation** dans les contrôleurs :

```csharp
using (MySqlConnection cnx = DbConnexion.Ouvrir())
using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
{
    cmd.Parameters.AddWithValue("@param", valeur);
    // Exécution de la requête
}
```

Les blocs `using` garantissent la **fermeture automatique** de la connexion, même en cas d'erreur.

---

## 5. Les modèles (`Models/`)

### Hiérarchie d'héritage

```
Personne (abstraite)
├── Patient
└── Medecin
```

### `Personne` — Classe abstraite de base

| Attribut | Type | Description |
|----------|------|-------------|
| `nom` | string | Nom de famille |
| `prenom` | string | Prénom |
| `dateNaissance` | DateTime | Date de naissance |

**Méthodes clés :**
- `CalculerAge()` → calcule l'âge à partir de la date de naissance
- `Presentation()` → méthode virtuelle retournant un affichage formaté
- Propriétés `NomComplet` → retourne `"prénom NOM"`

### `Patient`

Hérite de `Personne`. Ajoute :

| Attribut | Type | Description |
|----------|------|-------------|
| `numeroSecu` | string | N° de sécurité sociale (13 caractères) |
| `Allergies` | List\<string\> | Liste des allergies du patient |

**Méthode notable :** `EstMajeur()` → retourne `true` si le patient a ≥ 18 ans.

### `Medecin`

Hérite de `Personne`. Ajoute :

| Attribut | Type | Description |
|----------|------|-------------|
| `numeroRPPS` | string | N° d'inscription au répertoire RPPS |
| `specialite` | string | Spécialité médicale |
| `motDePasse` | string | Mot de passe hashé (BCrypt) |

### `Medicament`

| Attribut | Type | Description |
|----------|------|-------------|
| `Id` | int | Code du médicament |
| `nom` | string | Nom commercial |
| `dosage` | string | Dosage (ex: "500mg") |
| `molecules` | List\<Molecule\> | Molécules actives composant le médicament |

### `Molecule`

| Attribut | Type | Description |
|----------|------|-------------|
| `Id` | int | Code de la molécule |
| `nom` | string | Nom de la molécule (ex: "Paracétamol") |

### `Allergie`

| Attribut | Type | Description |
|----------|------|-------------|
| `Id` | int | Code de l'allergie |
| `libelle` | string | Libellé de l'allergie |

### `Ordonnance`

| Attribut | Type | Description |
|----------|------|-------------|
| `Id` | int | N° d'ordonnance |
| `prescripteur` | Medecin | Médecin prescripteur |
| `patient` | Patient | Patient concerné |
| `lignes` | List\<LignePrescription\> | Lignes de prescription |
| `dateEmission` | DateTime | Date d'émission |

### `LignePrescription`

| Attribut | Type | Description |
|----------|------|-------------|
| `medicament` | Medicament | Médicament prescrit |
| `posologie` | string | Instructions de dosage |
| `dureeJours` | int | Durée du traitement en jours |

### `OrdonnanceResume` (DTO)

Objet allégé utilisé uniquement pour l'**affichage** de l'historique dans les `DataGridView` :

| Attribut | Type | Description |
|----------|------|-------------|
| `Id` | int | N° d'ordonnance |
| `DateEmission` | DateTime | Date d'émission |
| `MedecinNom` | string | Nom du médecin |
| `MedecinSpecialite` | string | Spécialité du médecin |

---

## 6. Les contrôleurs (`Controllers/`)

### `MedecinController`

| Méthode | Retour | Description |
|---------|--------|-------------|
| `ObtenirTousLesMedecins()` | `List<Medecin>` | Récupère tous les médecins, triés par nom |
| `Authentifier(rpps, mdp)` | `Medecin` ou `null` | Authentification par RPPS + vérification BCrypt |
| `HasherMotsDePasseExistants()` | `void` | Migration : convertit les mots de passe en clair vers BCrypt |

### `PatientController`

| Méthode | Retour | Description |
|---------|--------|-------------|
| `ObtenirTousLesPatients()` | `List<Patient>` | Liste de tous les patients |
| `RechercherParNom(motCle)` | `List<Patient>` | Recherche par nom/prénom (LIKE) |
| `RechercherParNomEtAllergie(motCle, allergie)` | `List<Patient>` | Recherche combinée nom + allergie |
| `ObtenirParId(id)` | `Patient` | Fiche patient avec allergies chargées |
| `ObtenirHistorique(idPatient)` | `List<OrdonnanceResume>` | Historique des ordonnances |
| `AjouterPatient(...)` | `void` | Insertion d'un nouveau patient |
| `ModifierPatient(...)` | `void` | Mise à jour d'un patient existant |
| `SupprimerPatient(id)` | `void` | Suppression (protégée par contrainte FK) |

### `OrdonnanceController`

| Méthode | Retour | Description |
|---------|--------|-------------|
| `EnregistrerOrdonnance(...)` | `void` | Sauvegarde transactionnelle (ORDONNANCE + lignes CONTENIR) |
| `ObtenirLignes(idOrdonnance)` | `List<LignePrescription>` | Lignes de prescription avec détail médicament |
| `ObtenirStatsPrescriptions(debut, fin)` | `DataTable` | Statistiques agrégées par médicament (GROUP BY + COUNT) |

### `MedicamentController`

| Méthode | Retour | Description |
|---------|--------|-------------|
| `ObtenirTousLesMedicaments()` | `List<Medicament>` | Liste de tous les médicaments |
| `ObtenirMoleculesParMedicament(code)` | `List<Molecule>` | Molécules actives d'un médicament (JOIN sur COMPOSER) |

### `AllergieController`

| Méthode | Retour | Description |
|---------|--------|-------------|
| `ObtenirLibelles()` | `List<string>` | Liste des libellés d'allergies (pour les filtres) |

---

## 7. Les vues (`Views/`)

### Flux de navigation

```
LoginForm
    │ (authentification réussie)
    ▼
PatientListForm (écran principal)
    ├── [Double-clic patient] ──► PatientDetailForm
    │                                 └── [Double-clic ordonnance] ──► OrdonnanceListForm
    ├── [Nouveau Patient] ──────► PatientEditForm (mode création)
    ├── [Modifier] ─────────────► PatientEditForm (mode modification)
    ├── [Nouvelle Ordonnance] ──► OrdonnanceEditForm
    │                                 └── [Voir molécules] ──► MedicamentDetailForm
    └── [Tableau de bord] ──────► TableauBordForm
```

### Détail de chaque vue

#### `LoginForm` — Écran de connexion
- Saisie du **numéro RPPS** et du **mot de passe**
- Validation des champs obligatoires
- Appel à `MedecinController.Authentifier()` (vérification BCrypt)
- En cas de succès : ouverture de l'écran principal

#### `PatientListForm` — Écran principal
- **DataGridView** affichant : N°, Nom, Prénom, Date de naissance, N° Sécu
- **Zone de recherche** : champ texte + filtre par allergie (ComboBox)
- **Boutons d'action** : Nouveau, Modifier, Supprimer, Nouvelle Ordonnance, Tableau de bord
- Protection à la suppression : message explicite si le patient a des ordonnances (contrainte FK)

#### `PatientDetailForm` — Fiche patient
- Informations personnelles (nom, prénom, date de naissance, âge, n° sécu)
- Liste des **allergies** du patient
- **Historique des ordonnances** (DataGridView : date, médecin, spécialité)
- Double-clic sur une ordonnance → affichage des lignes de prescription

#### `PatientEditForm` — Création / Modification patient
- Formulaire double usage (création ou modification selon le constructeur)
- Champs : nom, prénom, date de naissance (dd/MM/yyyy), n° de sécurité sociale
- **Validation** : nom non vide, n° sécu = 13 caractères exactement

#### `OrdonnanceEditForm` — Création d'ordonnance
- Sélection du **médecin** et du **patient** (ComboBox)
- **Grille dynamique** de lignes de prescription :
  - Colonne ComboBox : choix du médicament
  - Colonne texte : posologie
  - Colonne numérique : durée en jours
- Boutons : Ajouter ligne, Supprimer ligne, Voir molécules
- Sauvegarde **transactionnelle** (tout ou rien)

#### `OrdonnanceListForm` — Historique d'un patient
- Liste des ordonnances à gauche (date, médecin, spécialité)
- **Détail dynamique** à droite : cliquer sur une ordonnance affiche ses lignes de prescription
- Affichage : médicament (nom + dosage), posologie, durée

#### `MedicamentDetailForm` — Composition d'un médicament
- Nom et dosage du médicament
- **Liste des molécules actives** (via la table d'association COMPOSER)
- Formulaire créé programmatiquement (sans Designer)

#### `TableauBordForm` — Tableau de bord statistiques
- Sélection d'une **plage de dates** (DateTimePicker début/fin)
- Affichage des **médicaments les plus prescrits** (nom + nombre de prescriptions)
- Tri décroissant par nombre de prescriptions
- Requête SQL avec `GROUP BY` et `COUNT(*)`

---

## 8. Les fichiers racine (`Program.cs`)

Point d'entrée de l'application. Le démarrage suit cette séquence :

```
1. Activation des styles visuels Windows
2. Migration automatique des mots de passe (plaintext → BCrypt)
3. Affichage du formulaire de connexion (LoginForm)
4. Si authentification réussie → lancement de PatientListForm
5. Sinon → fermeture de l'application
```

```csharp
static void Main()
{
    Application.EnableVisualStyles();
    Application.SetCompatibleTextRenderingDefault(false);

    // Migration des mots de passe non hashés
    new MedecinController().HasherMotsDePasseExistants();

    LoginForm login = new LoginForm();
    if (login.ShowDialog() == DialogResult.OK)
    {
        Application.Run(new PatientListForm());
    }
}
```

---

## 9. Sécurité

### Hashage des mots de passe avec BCrypt

**Problème résolu :** les mots de passe étaient stockés en clair dans la table `MEDECIN`.

**Solution implémentée :**

| Aspect | Détail |
|--------|--------|
| Bibliothèque | BCrypt.Net-Next 4.2.0 |
| Algorithme | Blowfish adaptatif avec sel automatique |
| Format du hash | `$2a$11$xxxxx...` (60 caractères) |
| Facteur de coût | 11 (2048 itérations) |

**Fonctionnement :**

```
AVANT (vulnérable) :     motDePasse == saisieUtilisateur        (comparaison en clair)
APRÈS (sécurisé)   :     BCrypt.Verify(saisieUtilisateur, hash) (vérification cryptographique)
```

**Migration automatique :** au démarrage, `HasherMotsDePasseExistants()` détecte les mots de passe qui ne commencent pas par `$2` et les convertit automatiquement en hash BCrypt.

### Protection contre les injections SQL

Toutes les requêtes utilisent des **paramètres nommés** (`@param`) via `MySqlCommand.Parameters.AddWithValue()`, empêchant toute injection SQL :

```csharp
cmd.Parameters.AddWithValue("@rpps", numeroRPPS);
cmd.Parameters.AddWithValue("@motCle", "%" + motCle + "%");
```

---

## 10. Les trois patterns d'accès aux données à retenir

### Pattern 1 : Lecture simple (`ExecuteReader`)

Utilisé pour récupérer une liste d'entités :

```csharp
using (MySqlConnection cnx = DbConnexion.Ouvrir())
using (MySqlCommand cmd = new MySqlCommand("SELECT * FROM PATIENT ORDER BY nom", cnx))
using (MySqlDataReader reader = cmd.ExecuteReader())
{
    while (reader.Read())
    {
        liste.Add(new Patient(reader.GetInt32("numPatient"), ...));
    }
}
```

### Pattern 2 : Écriture simple (`ExecuteNonQuery`)

Utilisé pour les INSERT, UPDATE, DELETE :

```csharp
using (MySqlConnection cnx = DbConnexion.Ouvrir())
using (MySqlCommand cmd = new MySqlCommand(
    "INSERT INTO PATIENT (nom, prenom, ...) VALUES (@nom, @prenom, ...)", cnx))
{
    cmd.Parameters.AddWithValue("@nom", nom);
    cmd.ExecuteNonQuery();
}
```

### Pattern 3 : Transaction

Utilisé quand plusieurs écritures doivent réussir ensemble (ou échouer ensemble) :

```csharp
using (MySqlConnection cnx = DbConnexion.Ouvrir())
using (MySqlTransaction transaction = cnx.BeginTransaction())
{
    try
    {
        // INSERT ordonnance
        // INSERT chaque ligne de prescription
        transaction.Commit();
    }
    catch
    {
        transaction.Rollback();
        throw;
    }
}
```

Ce pattern est utilisé dans `OrdonnanceController.EnregistrerOrdonnance()` pour garantir l'**atomicité** de la création d'ordonnance.

---

## 11. La base de données

### Schéma relationnel

```
┌──────────────┐         ┌───────────────────┐         ┌──────────────┐
│   MEDECIN    │         │    ORDONNANCE     │         │   PATIENT    │
├──────────────┤    1,n  ├───────────────────┤  n,1    ├──────────────┤
│ numMedecin PK│◄────────│ numMedecin FK     │────────►│ numPatient PK│
│ numeroRPPS   │         │ numPatient FK     │         │ nom          │
│ nom          │         │ numOrdonnance PK  │         │ prenom       │
│ prenom       │         │ dateEmission      │         │ dateNaissance│
│ specialite   │         └────────┬──────────┘         │ numeroSecu   │
│ motDePasse   │                  │ 1,n                └──────┬───────┘
└──────────────┘                  ▼                           │ n,m
                          ┌───────────────┐            ┌──────▼────────┐
                          │   CONTENIR    │            │ETRE_ALLERGIQUE│
                          ├───────────────┤            ├───────────────┤
                          │numOrdonnance FK│           │ numPatient FK │
                          │codeMedicament FK│          │ codeAllergie FK│
                          │ posologie     │            └───────┬───────┘
                          │ dureeJours    │                    │
                          └───────┬───────┘            ┌──────▼───────┐
                                  │ n,1                │   ALLERGIE   │
                          ┌───────▼───────┐            ├──────────────┤
                          │  MEDICAMENT   │            │codeAllergie PK│
                          ├───────────────┤            │ libelle      │
                          │codeMedicament PK│          └──────────────┘
                          │ nom           │
                          │ dosage        │
                          └───────┬───────┘
                                  │ n,m
                          ┌───────▼───────┐
                          │   COMPOSER    │
                          ├───────────────┤
                          │codeMedicament FK│
                          │codeMolecule FK │
                          └───────┬───────┘
                                  │ n,1
                          ┌───────▼───────┐
                          │   MOLECULE    │
                          ├───────────────┤
                          │codeMolecule PK│
                          │ nom           │
                          └───────────────┘
```

### Tables et colonnes

| Table | Clé primaire | Colonnes | Rôle |
|-------|-------------|----------|------|
| `MEDECIN` | `numMedecin` | numeroRPPS, nom, prenom, specialite, motDePasse | Médecins prescripteurs |
| `PATIENT` | `numPatient` | nom, prenom, dateNaissance, numeroSecu | Patients |
| `ALLERGIE` | `codeAllergie` | libelle | Référentiel des allergies |
| `ETRE_ALLERGIQUE` | (numPatient, codeAllergie) | — | Association patient ↔ allergie |
| `MEDICAMENT` | `codeMedicament` | nom, dosage | Référentiel des médicaments |
| `MOLECULE` | `codeMolecule` | nom | Molécules actives |
| `COMPOSER` | (codeMedicament, codeMolecule) | — | Association médicament ↔ molécule |
| `ORDONNANCE` | `numOrdonnance` | dateEmission, numMedecin (FK), numPatient (FK) | Ordonnances émises |
| `CONTENIR` | (numOrdonnance, codeMedicament) | posologie, dureeJours | Lignes de prescription |

### Relations clés

- **PATIENT ↔ ALLERGIE** : relation N:M via `ETRE_ALLERGIQUE`
- **MEDICAMENT ↔ MOLECULE** : relation N:M via `COMPOSER`
- **MEDECIN → ORDONNANCE** : relation 1:N (un médecin prescrit plusieurs ordonnances)
- **PATIENT → ORDONNANCE** : relation 1:N (un patient reçoit plusieurs ordonnances)
- **ORDONNANCE → CONTENIR → MEDICAMENT** : relation N:M avec attributs (posologie, durée)

---

## 12. Les missions implémentées

### Mission 1 — Sécurisation des mots de passe (BCrypt)

**Objectif :** remplacer le stockage des mots de passe en clair par un hashage sécurisé.

**Réalisations :**
- Intégration de la bibliothèque `BCrypt.Net-Next`
- Implémentation de `MedecinController.Authentifier()` avec `BCrypt.Verify()`
- Script de migration automatique `HasherMotsDePasseExistants()` au démarrage
- Le hash BCrypt inclut un **sel aléatoire** intégré, rendant chaque hash unique même pour des mots de passe identiques

### Mission 2 — Gestion multi-molécules des médicaments

**Objectif :** permettre la consultation de la composition moléculaire de chaque médicament.

**Réalisations :**
- Création des tables `MOLECULE` et `COMPOSER` (script `mission1_molecules.sql`)
- Modèle `Molecule.cs`
- Méthode `MedicamentController.ObtenirMoleculesParMedicament()` avec jointure SQL
- Vue `MedicamentDetailForm` accessible depuis l'écran de création d'ordonnance
- Bouton « Voir molécules » dans `OrdonnanceEditForm`

### Mission 3 — Tableau de bord statistique

**Objectif :** offrir une vue analytique des prescriptions sur une période donnée.

**Réalisations :**
- Vue `TableauBordForm` avec sélection de plage de dates
- Méthode `OrdonnanceController.ObtenirStatsPrescriptions()` utilisant `GROUP BY` + `COUNT(*)`
- Affichage des médicaments classés par nombre de prescriptions (ordre décroissant)
- Bouton « Tableau de bord » dans l'écran principal

---

## 13. Prérequis et installation

### Prérequis

- **Windows 10/11**
- **Visual Studio 2022** (ou supérieur) avec le workload « Développement .NET Desktop »
- **MySQL 8.x** installé et en cours d'exécution
- **.NET Framework 4.7.2** (inclus avec Windows 10+)

### Installation

1. **Cloner le dépôt :**
   ```bash
   git clone https://github.com/<votre-utilisateur>/GSB.Ordonnances.git
   ```

2. **Configurer la base de données MySQL :**
   - Créer la base `gsb_ordonnances` et l'utilisateur `gsb` :
     ```sql
     CREATE DATABASE gsb_ordonnances;
     CREATE USER 'gsb'@'localhost' IDENTIFIED BY 'gsbpass';
     GRANT ALL PRIVILEGES ON gsb_ordonnances.* TO 'gsb'@'localhost';
     ```
   - Importer le schéma de base (tables PATIENT, MEDECIN, ALLERGIE, MEDICAMENT, ORDONNANCE, CONTENIR, ETRE_ALLERGIQUE)
   - Exécuter les scripts de mission :
     ```bash
     mysql -u gsb -p gsb_ordonnances < scripts/mission1_molecules.sql
     ```

3. **Ouvrir la solution dans Visual Studio :**
   - Ouvrir `GSB.Ordonnances.sln`
   - Restaurer les packages NuGet (automatique)
   - Compiler et lancer (F5)

4. **Connexion :**
   - Utiliser un numéro RPPS et mot de passe d'un médecin existant en base
   - Au premier lancement, les mots de passe en clair sont automatiquement hashés

---

## Auteurs

- **Zaynab Nour Ebad**

---

*Projet réalisé dans le cadre du BTS SIO — Option SLAM*
