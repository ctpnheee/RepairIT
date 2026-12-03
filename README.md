# RepairIT

[![CI](https://github.com/ctpnheee/RepairIT/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/ctpnheee/RepairIT/actions/workflows/ci.yml)

RepairIT est une application pour une entreprise qui vend et répare des ordinateurs.
Elle est découpée en plusieurs petits services (microservices) et une interface web en Blazor.

Projet réalisé dans le cadre du cours .NET / C# (EFREI, ING2).

**Équipe :**
- Nhi ([@ctpnheee](https://github.com/ctpnheee))
- Jhermaine ([@jhermaine14](https://github.com/jhermaine14))

## Les projets

| Projet | Rôle | Port |
|---|---|---|
| `RepairIT.Client` | Interface web (Blazor WebAssembly) | 5000 |
| `RepairIT.CatalogService` | API du catalogue d'ordinateurs | 5101 |
| `RepairIT.RepairService` | API des réparations (prochaine version) | 5102 |
| `RepairIT.SalesService` | API des ventes (prochaine version) | 5103 |
| `RepairIT.AuthentificationService` | API des utilisateurs | 5104 |
| `RepairIT.Shared` | Modèles, enums et DTOs utilisés par tous les projets | – |

Les tests unitaires sont dans le dossier `tests/` (un projet de tests par projet testé).

## Nos choix

- **Une base SQLite par service** : chaque API a sa propre base (`catalog.db`, `users.db`).
  Comme ça un service ne dépend pas de la base d'un autre.
- **Controller → Service → DbContext** : le contrôleur reçoit la requête, le service fait le travail,
  et le `DbContext` (EF Core) parle à la base. Le contrôleur ne touche jamais directement à la base.
- **Injection de dépendances** : les services sont enregistrés dans `Program.cs` avec `AddScoped`,
  ce qui permet de les remplacer par des mocks (Moq) dans les tests.
- **DTOs** : l'API reçoit et renvoie des DTOs (dans `RepairIT.Shared/Dtos`), pas directement les entités.
  Les règles de validation (champs obligatoires, valeurs min/max) sont mises sur les DTOs.
- **Logs** avec `ILogger` (ajout, modification, suppression, id introuvable).
- **Configuration** : les chaînes de connexion sont dans `appsettings.json`.
- **La base se crée toute seule** : au lancement, l'API applique les migrations et ajoute quelques
  données d'exemple si la base est vide (10 ordinateurs dans le catalogue, 1 administrateur et
  2 gestionnaires côté utilisateurs). Les fichiers `.db` ne sont pas versionnés.

## Les tables

### Ordinateur (`catalog.db`)

| Champ | Type C# | Type SQLite | Remarque |
|---|---|---|---|
| Id | int | INTEGER | Clé primaire |
| Nom | string | TEXT | |
| Marque | string | TEXT | |
| Modele | string | TEXT | |
| NumeroSerie | string | TEXT | |
| Processeur | string | TEXT | |
| Ram | int | INTEGER | En Go |
| StockageGo | int | INTEGER | Taille du disque en Go |
| TypeStockage | enum | INTEGER | HDD, SSD, NVMe |
| Prix | decimal | TEXT | |
| QuantiteEnStock | int | INTEGER | |
| Etat | enum | INTEGER | Neuf, Reconditionne, Occasion |
| DateAjout | DateTime | TEXT | Remplie automatiquement |

### Utilisateur (`users.db`)

| Champ | Type C# | Type SQLite | Remarque |
|---|---|---|---|
| Id | int | INTEGER | Clé primaire |
| UserKeycloak | string | TEXT | `"non-assigne"` tant que Keycloak n'est pas branché |
| Nom | string | TEXT | |
| Prenom | string | TEXT | |
| Email | string | TEXT | |
| Role | enum | INTEGER | Gestionnaire (par défaut) ou Administrateur |
| EstActif | bool | INTEGER | `true` par défaut |
| DateCreation | DateTime | TEXT | Remplie automatiquement |

On ne stocke aucun mot de passe : la connexion sera gérée par Keycloak.

## Lancer le projet

Il faut le **SDK .NET 10** (`dotnet --version` doit afficher 10.x).

```bash
git clone git@github.com:ctpnheee/RepairIT.git
cd RepairIT
dotnet tool restore
```

**Sur Windows** : double-cliquer sur `start-all.cmd`.
Le script compile la solution, puis ouvre une fenêtre par projet.

**Sur Mac / Linux** : `start-all.cmd` ne marche que sur Windows, on utilise donc `start-all.sh` :

```bash
./start-all.sh
```

Tous les projets tournent dans le même terminal, et `Ctrl+C` les arrête tous.
Si le terminal répond `permission denied`, il faut d'abord rendre le script exécutable avec `chmod +x start-all.sh`.

Pour lancer un seul projet :

```bash
dotnet run --project src/RepairIT.CatalogService
```

Ensuite :
- le site : http://localhost:5000
- l'API du catalogue : http://localhost:5101/api/ordinateurs

## Tester les API avec Swagger

Chaque API a une page Swagger qui liste toutes ses routes. On peut les tester directement
depuis le navigateur (bouton *Try it out*, puis *Execute*).

| API | Swagger |
|---|---|
| Catalogue | http://localhost:5101/swagger |
| Réparations | http://localhost:5102/swagger |
| Utilisateurs | http://localhost:5104/swagger |

## Lancer les tests

```bash
dotnet test
```

La CI (GitHub Actions) lance la compilation et les tests à chaque push et à chaque pull request,
puis calcule la couverture de code (minimum 50 %). Le rapport est visible dans l'onglet *Actions*.

## Les routes de l'API

### Catalogue – `http://localhost:5101`

| Méthode | Route | Description | Réponses |
|---|---|---|---|
| GET | `/api/ordinateurs` | Liste des ordinateurs (triés par nom) | 200 |
| GET | `/api/ordinateurs/{id}` | Un ordinateur | 200, 404 |
| POST | `/api/ordinateurs` | Ajouter un ordinateur | 201, 400 |
| PUT | `/api/ordinateurs/{id}` | Modifier un ordinateur | 200, 400, 404 |
| DELETE | `/api/ordinateurs/{id}` | Supprimer un ordinateur | 204, 404 |

Exemple de corps pour POST / PUT :

```json
{
  "nom": "PC Bureau",
  "marque": "Dell",
  "modele": "OptiPlex 7010",
  "numeroSerie": "DL-7010-001",
  "processeur": "Intel Core i5",
  "ram": 16,
  "stockageGo": 512,
  "typeStockage": "SSD",
  "prix": 799.99,
  "quantiteEnStock": 3,
  "etat": "Neuf"
}
```

### Utilisateurs – `http://localhost:5104`

| Méthode | Route | Description | Réponses |
|---|---|---|---|
| GET | `/api/utilisateurs` | Liste des utilisateurs (triés par nom) | 200 |
| GET | `/api/utilisateurs/{id}` | Un utilisateur | 200, 404 |
| POST | `/api/utilisateurs` | Créer un utilisateur | 201, 400 |

Exemple de corps pour POST (le rôle est facultatif, `Gestionnaire` par défaut) :

```json
{
  "nom": "Petit",
  "prenom": "Eva",
  "email": "eva.petit@repairit.fr",
  "role": "Gestionnaire"
}
```

L'utilisateur créé reçoit automatiquement `"userKeycloak": "non-assigne"` et `"estActif": true`.

Toutes ces routes peuvent être testées depuis Swagger (voir plus haut).
Des exemples de requêtes sont aussi dans les fichiers `.http` de chaque projet.
