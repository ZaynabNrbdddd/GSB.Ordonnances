# GSB Ordonnances

Application de bureau qui permet à un médecin de **gérer ses patients** et de **rédiger des ordonnances**, pour le laboratoire Galaxy Swiss Bourdin (GSB).

Projet réalisé seule dans le cadre du BTS SIO, option SLAM : C# WinForms, base MySQL lancée avec Docker, architecture MVC.

![Liste des patients](docs/captures/02-liste-patients.png)

> **Vidéo de démonstration :** *lien à ajouter*

| Je veux... | Aller à |
| --- | --- |
| Comprendre ce que fait l'application | [1. L'application en bref](#1-lapplication-en-bref) |
| La lancer sur mon poste | [2. Installer et lancer](#2-installer-et-lancer) |
| Savoir m'en servir | [3. Mode d'emploi](#3-mode-demploi) |
| Comprendre comment elle est construite | [4. Comment elle est construite](#4-comment-elle-est-construite) |
| Voir les évolutions du BTS blanc | [5. Évolutions réalisées](#5-évolutions-réalisées) |

---

## 1. L'application en bref

| Besoin du médecin | Ce que fait l'application |
| --- | --- |
| Accès réservé | Connexion avec le **numéro RPPS** (identifiant national des professionnels de santé) et un mot de passe protégé par **BCrypt** |
| Retrouver un patient | Liste des patients, **recherche par nom** et **filtre par allergie** |
| Tenir les dossiers à jour | Créer, modifier et supprimer un patient |
| Connaître le patient | Fiche avec **âge calculé**, **allergies** et **historique des ordonnances** |
| Prescrire | Ordonnance de **plusieurs médicaments**, chacun avec sa posologie et sa durée |
| Vérifier un médicament | **Molécules actives** qui composent chaque médicament |
| Suivre les prescriptions | **Tableau de bord** des médicaments les plus prescrits sur une période |

| Composant | Technologie |
| --- | --- |
| Langage et interface | C# (.NET Framework 4.7.2), Windows Forms |
| Base de données | MySQL 8 dans un conteneur Docker, administrée avec phpMyAdmin |
| Bibliothèques (NuGet) | MySql.Data 9.7.0, BCrypt.Net-Next 4.2.0 |
| Outils | Visual Studio 2022, Docker Desktop, Git et GitHub |

---

## 2. Installer et lancer

### Ce qu'il faut sur le poste

Windows 10 ou 11, **Docker Desktop** et **Visual Studio 2022** avec la charge de travail « Développement .NET Desktop ».

### Les 4 étapes

**1. Récupérer le projet**

```bash
git clone https://github.com/ZaynabNrbdddd/GSB.Ordonnances.git
cd GSB.Ordonnances
```

**2. Démarrer la base de données**

Docker Desktop doit être ouvert (indication « Engine running »). Puis, depuis le dossier `database` :

```bash
cd database
docker compose up -d
```

Au premier lancement, MySQL crée la base `gsb_ordonnances`, ses 9 tables et le jeu de test à partir de `gsb_ordonnances.sql`. Cela prend environ 30 secondes. La commande `docker ps` doit montrer deux conteneurs :

| Conteneur | Adresse | Rôle |
| --- | --- | --- |
| `gsb-mysql` | `localhost:3306` | La base de données |
| `gsb-phpmyadmin` | <http://localhost:8080> | Consulter les tables dans le navigateur (utilisateur `gsb`, mot de passe `gsbpass`) |

**3. Lancer l'application**

Ouvrir `GSB.Ordonnances.sln` dans Visual Studio, puis appuyer sur **F5**. Les paquets NuGet se restaurent automatiquement.

**4. Se connecter avec un compte de test**

| Médecin | Spécialité | N° RPPS | Mot de passe |
| --- | --- | --- | --- |
| Paul DURAND | Généraliste | `10101010101` | `secret` |
| Claire MARTIN | Cardiologue | `20202020202` | `secret` |

Le jeu de test contient aussi 6 patients (dont Marie DUPONT et Emma PETIT, allergiques à la pénicilline), 4 médicaments, 4 molécules, 3 allergies et 2 ordonnances.

> Dans le script SQL, les mots de passe sont écrits en clair. Au premier démarrage, l'application les remplace automatiquement par leur empreinte BCrypt (voir [5.1](#51-sécurisation-des-mots-de-passe)).

<details>
<summary><b>Si quelque chose ne marche pas</b></summary>

| Ce que je vois | Cause | Solution |
| --- | --- | --- |
| `docker` n'est pas reconnu, ou « cannot connect to the Docker daemon » | Docker Desktop n'est pas lancé | Ouvrir Docker Desktop et attendre « Engine running » |
| « no configuration file provided » | La commande n'est pas lancée depuis le dossier `database` | `cd database` puis relancer |
| L'application affiche une erreur de connexion MySQL | La base n'est pas encore prête | Attendre 30 secondes, vérifier avec `docker ps`, relancer F5 |
| « port 3306 is already allocated » | Un autre MySQL tourne déjà (WAMP, XAMPP...) | Arrêter cet autre MySQL, puis `docker compose up -d` |
| Je veux repartir d'une base propre | Les données sont gardées dans un volume Docker | `docker compose down -v` puis `docker compose up -d` (efface toutes les données) |

Pour arrêter la base sans rien perdre : `docker compose stop`.
</details>

---

## 3. Mode d'emploi

Chaque fenêtre de l'application, dans l'ordre où le médecin les rencontre.

```mermaid
flowchart LR
    L[Connexion] --> P[Liste des patients]
    P -- double clic --> D[Fiche patient]
    D -- double clic sur une ordonnance --> O[Ordonnances du patient]
    P -- Nouveau Patient / Modifier --> E[Formulaire patient]
    P -- Nouvelle Ordonnance --> N[Nouvelle ordonnance]
    N -- Voir molécules --> M[Détail du médicament]
    P -- Tableau de bord --> T[Tableau de bord]

    classDef ajout fill:#FBF1D6,stroke:#C9A227
    class M,T ajout
```

*En jaune : les écrans ajoutés lors du BTS blanc.*

### 3.1 Se connecter

Saisir le **numéro RPPS** et le **mot de passe**, puis cliquer sur **Connexion**. Si un champ est vide ou si les identifiants sont faux, un message l'indique et l'accès est refusé.

![Connexion](docs/captures/01-connexion.png)

### 3.2 Retrouver un patient

L'écran principal liste les patients (numéro, nom, prénom, date de naissance, numéro de sécurité sociale), triés par nom.

On peut **chercher par nom** dans le champ « Rechercher », **filtrer par allergie** dans la liste déroulante, ou combiner les deux. **Réinitialiser** réaffiche tous les patients.

![Filtre par allergie](docs/captures/03-recherche-allergie.png)

### 3.3 Créer, modifier ou supprimer un patient

**Nouveau Patient** ouvre un formulaire vide, **Modifier** ouvre celui du patient sélectionné. L'enregistrement est refusé si le nom est vide ou si le numéro de sécurité sociale ne fait pas exactement 13 caractères.

![Nouveau patient](docs/captures/04-nouveau-patient.png)

**Supprimer** demande une confirmation. Si le patient a déjà des ordonnances, la suppression est refusée pour ne pas perdre son historique médical, avec un message clair.

![Suppression refusée](docs/captures/10-suppression-refusee.png)

### 3.4 Consulter la fiche d'un patient

Un **double clic** sur un patient ouvre sa fiche : informations personnelles avec l'**âge calculé**, **allergies**, et **historique de ses ordonnances** (date, médecin, spécialité).

![Fiche patient](docs/captures/05-fiche-patient.png)

Un double clic sur une ordonnance de l'historique ouvre le détail : la liste des ordonnances en haut, le contenu de celle qui est sélectionnée en bas (posologie, durée, médicament et dosage).

![Ordonnances du patient](docs/captures/06-ordonnances-patient.png)

### 3.5 Rédiger une ordonnance

1. Cliquer sur **Nouvelle Ordonnance**.
2. Choisir le **médecin** et le **patient**.
3. Cliquer sur **Ajouter** pour chaque médicament, puis remplir la ligne : médicament, posologie, durée en jours. **Supprimer** retire la ligne sélectionnée.
4. Cliquer sur **Enregistrer**.

L'ordonnance est refusée s'il manque le médecin, le patient ou au moins une ligne remplie. L'ordonnance et toutes ses lignes sont enregistrées **en une seule fois** : si une erreur survient, rien n'est enregistré.

![Nouvelle ordonnance](docs/captures/07-nouvelle-ordonnance.png)

![Ordonnance enregistrée](docs/captures/11-ordonnance-enregistree.png)

### 3.6 Voir la composition d'un médicament

Dans la nouvelle ordonnance, sélectionner une ligne puis cliquer sur **Voir molécules** : la fenêtre affiche le nom, le dosage et les **molécules actives** du médicament.

![Molécules d'un médicament](docs/captures/08-molecules.png)

### 3.7 Consulter le tableau de bord

**Tableau de bord** affiche les médicaments les plus prescrits entre deux dates, du plus prescrit au moins prescrit. Par défaut, la période couvre le dernier mois : choisir les dates, puis cliquer sur **Rechercher**.

![Tableau de bord](docs/captures/09-tableau-de-bord.png)

### Scénario de démonstration (5 minutes)

1. Se connecter avec le RPPS `10101010101` et le mot de passe `secret`.
2. Filtrer sur l'allergie « Pénicilline » et cliquer sur **Rechercher** : Marie DUPONT et Emma PETIT apparaissent.
3. Double-cliquer sur Marie DUPONT, puis sur son ordonnance : Doliprane et Amoxicilline.
4. Essayer de supprimer Marie DUPONT : c'est refusé, elle a une ordonnance.
5. Créer une ordonnance pour Jean LEROY avec l'Augmentin, puis **Voir molécules** : amoxicilline et acide clavulanique.
6. Ouvrir le tableau de bord, mettre la date de début au 01/05/2026 et la date de fin au lendemain, puis **Rechercher** : le Doliprane arrive en tête.

---

## 4. Comment elle est construite

### 4.1 Architecture MVC

Le code est séparé en couches : chaque couche a un seul rôle et ne parle qu'à sa voisine.

```mermaid
flowchart LR
    V["<b>Vues</b><br/>formulaires WinForms<br/>(ce que voit le médecin)"]
    C["<b>Contrôleurs</b><br/>requêtes SQL<br/>et règles métier"]
    M["<b>Modèles</b><br/>Patient, Medecin,<br/>Ordonnance..."]
    D["<b>DataAccess</b><br/>DbConnexion"]
    B[("MySQL<br/>(Docker)")]
    V -- appelle --> C
    C -- renvoie des --> M
    M -. affichés par .-> V
    C --> D --> B
```

| Couche | Rôle | Exemple |
| --- | --- | --- |
| **Vue** | Afficher les données et réagir aux clics. Aucune requête SQL. | `PatientListForm` appelle `RechercherParNomEtAllergie()` au clic sur Rechercher |
| **Contrôleur** | Exécuter les requêtes et transformer les résultats en objets | `PatientController` lit la table PATIENT et renvoie une `List<Patient>` |
| **Modèle** | Représenter une donnée métier | `Patient` hérite de `Personne`, qui calcule l'âge avec `CalculerAge()` |
| **DataAccess** | Centraliser la connexion à la base | `DbConnexion.Ouvrir()` renvoie une connexion ouverte |

<details>
<summary><b>Organisation des dossiers</b></summary>

```
GSB.Ordonnances/
├── GSB.Ordonnances.sln            solution Visual Studio
├── database/
│   ├── docker-compose.yml         MySQL 8 + phpMyAdmin
│   └── gsb_ordonnances.sql        tables + jeu de test
├── docs/captures/                 captures d'écran de ce README
└── GSB.Ordonnances/
    ├── Program.cs                 démarrage : migration BCrypt, connexion, écran principal
    ├── DataAccess/DbConnexion.cs  connexion MySQL centralisée
    ├── Models/                    Personne (abstraite), Patient, Medecin, Medicament,
    │                              Molecule, Allergie, Ordonnance, LignePrescription,
    │                              OrdonnanceResume
    ├── Controllers/               Medecin, Patient, Ordonnance, Medicament, Allergie
    └── Views/                     LoginForm, PatientListForm, PatientEditForm,
                                   PatientDetailForm, OrdonnanceEditForm,
                                   OrdonnanceListForm, MedicamentDetailForm,
                                   TableauBordForm
```
</details>

### 4.2 Base de données

La base vient d'un MCD Merise traduit en MLD. Elle compte 9 tables : 7 d'origine, plus MOLECULE et COMPOSER ajoutées au BTS blanc.

```mermaid
erDiagram
    MEDECIN ||--o{ ORDONNANCE : "rédige"
    PATIENT ||--o{ ORDONNANCE : "reçoit"
    ORDONNANCE ||--|{ CONTENIR : "contient"
    MEDICAMENT ||--o{ CONTENIR : "est prescrit dans"
    PATIENT ||--o{ ETRE_ALLERGIQUE : "a"
    ALLERGIE ||--o{ ETRE_ALLERGIQUE : "concerne"
    MEDICAMENT ||--o{ COMPOSER : "est composé de"
    MOLECULE ||--o{ COMPOSER : "entre dans"

    MEDECIN { int numMedecin PK
              char numeroRPPS
              string nom
              string prenom
              string specialite
              string motDePasse "empreinte BCrypt" }
    PATIENT { int numPatient PK
              string nom
              string prenom
              date dateNaissance
              char numeroSecu }
    ORDONNANCE { int numOrdonnance PK
                 datetime dateEmission
                 int numMedecin FK
                 int numPatient FK }
    CONTENIR { int numOrdonnance PK, FK
               int codeMedicament PK, FK
               string posologie
               int dureeJours }
    MEDICAMENT { int codeMedicament PK
                 string nom
                 string dosage }
    ALLERGIE { int codeAllergie PK
               string libelle }
    ETRE_ALLERGIQUE { int numPatient PK, FK
                      int codeAllergie PK, FK }
    MOLECULE { int codeMolecule PK
               string nom }
    COMPOSER { int codeMedicament PK, FK
               int codeMolecule PK, FK }
```

Trois tables d'association gèrent les liens « plusieurs à plusieurs » : **CONTENIR** (une ordonnance contient plusieurs médicaments, avec posologie et durée), **ETRE_ALLERGIQUE** et **COMPOSER**.

### 4.3 Exemple : ce qui se passe quand on enregistre une ordonnance

```mermaid
sequenceDiagram
    actor M as Médecin
    participant V as OrdonnanceEditForm
    participant C as OrdonnanceController
    participant DB as MySQL

    M->>V: clique sur Enregistrer
    V->>V: vérifie médecin, patient et lignes
    V->>C: EnregistrerOrdonnance(médecin, patient, lignes)
    C->>DB: BEGIN TRANSACTION
    C->>DB: INSERT INTO ORDONNANCE
    loop pour chaque ligne
        C->>DB: INSERT INTO CONTENIR
    end
    alt tout s'est bien passé
        C->>DB: COMMIT
        V-->>M: « Ordonnance enregistrée avec succès »
    else une erreur survient
        C->>DB: ROLLBACK
        V-->>M: message d'erreur, rien n'est enregistré
    end
```

---

## 5. Évolutions réalisées

Lors du BTS blanc, j'ai fait évoluer l'application existante en réalisant trois missions.

### 5.1 Sécurisation des mots de passe

**Avant :** les mots de passe étaient stockés en clair et comparés tels quels.
**Après :** seule leur **empreinte BCrypt** est stockée.

```mermaid
sequenceDiagram
    actor M as Médecin
    participant A as Application
    participant DB as MySQL
    Note over A,DB: Au démarrage : HasherMotsDePasseExistants()<br/>remplace chaque mot de passe en clair par son empreinte
    M->>A: RPPS + mot de passe
    A->>DB: SELECT ... WHERE numeroRPPS = @rpps
    DB-->>A: empreinte stockée
    A->>A: BCrypt.Verify(mot de passe saisi, empreinte)
    A-->>M: accès accordé ou refusé
```

Chaque empreinte contient un **sel aléatoire** : deux médecins avec le même mot de passe n'ont jamais la même empreinte, et on ne peut pas retrouver le mot de passe à partir de la base.

### 5.2 Composition des médicaments en molécules

Tables `MOLECULE` et `COMPOSER`, classe `Molecule`, méthode `MedicamentController.ObtenirMoleculesParMedicament()` (jointure entre les trois tables), et fenêtre `MedicamentDetailForm` ouverte par le bouton **Voir molécules**.

### 5.3 Tableau de bord des prescriptions

Fenêtre `TableauBordForm` avec une période au choix, et méthode `OrdonnanceController.ObtenirStatsPrescriptions()` :

```sql
SELECT m.nom, COUNT(*) AS nbPrescriptions
FROM CONTENIR c
JOIN ORDONNANCE o ON o.numOrdonnance = c.numOrdonnance
JOIN MEDICAMENT m ON m.codeMedicament = c.codeMedicament
WHERE o.dateEmission BETWEEN @debut AND @fin
GROUP BY m.codeMedicament, m.nom
ORDER BY nbPrescriptions DESC
```

---

## 6. Sécurité et fiabilité

| Risque | Ce qui est en place |
| --- | --- |
| Injection SQL (OWASP A03) | Toutes les requêtes qui utilisent une saisie sont **paramétrées** (`@rpps`, `@nom`...), jamais construites par concaténation |
| Vol des mots de passe (OWASP A02) | Empreintes **BCrypt** avec sel, aucun mot de passe en clair en base |
| Ordonnance à moitié enregistrée | **Transaction** : soit l'ordonnance et toutes ses lignes sont enregistrées, soit rien |
| Perte de l'historique médical | Clés étrangères `ON DELETE RESTRICT` : un patient ou un médecin qui a des ordonnances ne peut pas être supprimé |
| Données incohérentes | Contrôles de saisie (nom obligatoire, n° de sécurité sociale de 13 caractères, ordonnance complète) et contraintes `UNIQUE` en base |

## 7. Limites connues et pistes d'amélioration

| Limite actuelle | Amélioration envisagée |
| --- | --- |
| Les identifiants de connexion à la base sont écrits dans `DbConnexion.cs` | Les déplacer dans `App.config` |
| Le médecin prescripteur se choisit dans une liste, même après connexion | Pré-remplir avec le médecin connecté |
| Le tableau de bord ne compte pas les ordonnances du jour de fin (la date de fin est prise à minuit) | Passer la fin de journée à la requête |
| Les molécules s'ajoutent uniquement en SQL | Un écran de gestion des médicaments et molécules |
| Pas de vérification des allergies au moment de prescrire | Alerter si un médicament contient une molécule à laquelle le patient est allergique |
