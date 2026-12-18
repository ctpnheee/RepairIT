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
| `RepairIT.RepairService` | API des réparations | 5102 |
| `RepairIT.SalesService` | API des ventes et du tableau de bord (V3) | 5103 |
| `RepairIT.AuthentificationService` | API des utilisateurs | 5104 |
| `RepairIT.CustomerService` | API des clients | 5105 |
| `RepairIT.Shared` | Modèles, enums et DTOs utilisés par tous les projets | – |

Les tests unitaires sont dans le dossier `tests/` (un projet de tests par projet testé).

## Nos choix

- **PostgreSQL dans Docker** : un seul serveur PostgreSQL (port 5432), lancé avec `docker-compose.yml`.
- **Une base par service** : chaque API a sa propre base dans ce serveur. Comme ça un service ne
  dépend pas de la base d'un autre.

  | Service | Base |
  |---|---|
  | CatalogService | `repairit_catalog` |
  | AuthentificationService | `repairit_users` |
  | CustomerService | `repairit_customers` |
  | RepairService | `repairit_repairs` |
  | SalesService | `repairit_sales` |

- **Controller → Service → DbContext** : le contrôleur reçoit la requête, le service fait le travail,
  et le `DbContext` (EF Core) parle à la base. Le contrôleur ne touche jamais directement à la base.
- **Injection de dépendances** : les services sont enregistrés dans `Program.cs` avec `AddScoped`,
  ce qui permet de les remplacer par des mocks (Moq) dans les tests.
- **DTOs** : l'API reçoit et renvoie des DTOs (dans `RepairIT.Shared/Dtos`), pas directement les entités.
  Les règles de validation (champs obligatoires, téléphone, email, montant > 0…) sont mises sur les DTOs.
- **Logs** avec `ILogger` (ajout, modification, suppression, changement de statut, id introuvable).
- **Configuration** : les chaînes de connexion sont dans le `appsettings.json` de chaque service.
- **Dates en UTC** : les dates sont stockées dans des colonnes PostgreSQL `timestamp with time zone`.
  Pour les ventes, un `TimeProvider` fournit l'heure UTC utilisée à la création et pour le mois courant.
- **La base se crée toute seule** : au lancement, chaque API crée sa base, applique les migrations et
  ajoute quelques données d'exemple si la table est vide :
  10 ordinateurs, 1 administrateur et 2 gestionnaires, 3 clients, 3 réparations et 10 ventes.
- **Tableau de bord des ventes avec LINQ et async/await** : `GroupBy` regroupe les ventes
  par année/mois ou par ordinateur, `Count` compte les ventes et `Sum` additionne leurs montants.
  `OrderByDescending` et `Take` servent au classement des produits les plus vendus.
  Les requêtes EF Core sont exécutées avec `ToListAsync` et les ajouts avec `SaveChangesAsync`.
- **Swagger** sur chaque API pour voir et tester les routes.

## Les tables

### Ordinateur (`repairit_catalog`)

| Champ | Type C# | Type PostgreSQL | Remarque |
|---|---|---|---|
| Id | int | integer | Clé primaire |
| Nom | string | text | |
| Marque | string | text | |
| Modele | string | text | |
| NumeroSerie | string | text | |
| Processeur | string | text | |
| Ram | int | integer | En Go |
| StockageGo | int | integer | Taille du disque en Go |
| TypeStockage | enum | integer | HDD, SSD, NVMe |
| Prix | decimal | numeric | |
| QuantiteEnStock | int | integer | |
| Etat | enum | integer | Neuf, Reconditionne, Occasion |
| DateAjout | DateTime | timestamp with time zone | Remplie automatiquement |

### Utilisateur (`repairit_users`)

| Champ | Type C# | Type PostgreSQL | Remarque |
|---|---|---|---|
| Id | int | integer | Clé primaire |
| UserKeycloak | string | text | `"non-assigne"` tant que Keycloak n'est pas branché |
| Nom | string | text | |
| Prenom | string | text | |
| Email | string | text | |
| Role | enum | integer | Gestionnaire (par défaut) ou Administrateur |
| EstActif | bool | boolean | `true` par défaut |
| DateCreation | DateTime | timestamp with time zone | Remplie automatiquement |

On ne stocke aucun mot de passe : la connexion sera gérée par Keycloak.

### Client (`repairit_customers`)

| Champ | Type C# | Type PostgreSQL | Remarque |
|---|---|---|---|
| Id | int | integer | Clé primaire |
| Nom | string | text | Obligatoire |
| Prenom | string | text | Obligatoire |
| Telephone | string | text | Obligatoire |
| Email | string? | text | Facultatif |
| AdressePostale | string? | text | Facultative |
| DateCreation | DateTime | timestamp with time zone | Remplie automatiquement |

### Reparation (`repairit_repairs`)

| Champ | Type C# | Type PostgreSQL | Remarque |
|---|---|---|---|
| Id | int | integer | Clé primaire |
| TypeReparation | enum | integer | Voir la liste plus bas |
| Description | string | text | |
| DateDepot | DateTime | timestamp with time zone | Remplie à l'enregistrement |
| DateCloture | DateTime? | timestamp with time zone | Vide tant que la réparation n'est pas clôturée |
| Statut | enum | integer | `EnAttente` par défaut |
| Montant | decimal | numeric | Rempli à la clôture |
| ClientId | int | integer | Id du client (CustomerService) |
| OrdinateurId | int | integer | Id de l'ordinateur (CatalogService) |
| UtilisateurId | int | integer | Id du gestionnaire (AuthentificationService) |

Chaque service a sa propre base, donc `ClientId`, `OrdinateurId` et `UtilisateurId` sont de simples
numéros (pas de clé étrangère entre les bases).

**Types de réparation** : `Diagnostic`, `ReinstallationWindows`, `NettoyageComplet`, `ChangementEcran`,
`ChangementSsd`, `ChangementRam`, `ChangementBatterie`, `SuppressionVirus`, `RecuperationDonnees`.

**Statuts** : `EnAttente`, `Diagnostic`, `EnCours`, `Termine`, `Livre`, `Annule`.

### Vente (`repairit_sales`)

Le modèle C# `Vente` est enregistré dans la table PostgreSQL `Ventes`.

| Champ | Type C# | Type PostgreSQL | Remarque |
|---|---|---|---|
| Id | int | integer | Clé primaire, générée automatiquement |
| DateVente | DateTime | timestamp with time zone | Date de la vente, définie automatiquement en UTC |
| Montant | decimal | numeric | Montant enregistré pour la vente, strictement supérieur à 0 |
| ClientId | int | integer | Id du client (CustomerService), strictement positif |
| UtilisateurId | int | integer | Id du gestionnaire (AuthentificationService), strictement positif |
| OrdinateurId | int | integer | Id de l'ordinateur (CatalogService), strictement positif |

Les règles de montant et d'identifiants positifs sont validées par le DTO de création.
Les trois identifiants sont des références logiques vers les autres services :
il n'y a pas de clé étrangère entre leurs bases.

## Lancer le projet

Il faut :
- le **SDK .NET 10** (`dotnet --version` doit afficher 10.x)
- **Docker Desktop** (lancé) pour PostgreSQL

```bash
git clone git@github.com:ctpnheee/RepairIT.git
cd RepairIT
dotnet tool restore
```

**Sur Windows** : double-cliquer sur `start-all.cmd`.
Le script démarre PostgreSQL, compile la solution, puis ouvre une fenêtre par projet.

**Sur Mac / Linux** : `start-all.cmd` ne marche que sur Windows, on utilise donc `start-all.sh` :

```bash
./start-all.sh
```

Tous les projets tournent dans le même terminal, et `Ctrl+C` les arrête tous (PostgreSQL reste allumé).
Si le terminal répond `permission denied`, il faut d'abord rendre le script exécutable avec `chmod +x start-all.sh`.

Pour lancer un seul projet, il faut d'abord démarrer PostgreSQL :

```bash
docker compose up -d
dotnet run --project src/RepairIT.CatalogService
```

Si les projets sont déjà lancés avec `start-all.cmd` ou `start-all.sh`,
ouvrir directement http://localhost:5103/swagger.

Pour lancer uniquement l'API des ventes et tester la V3, depuis la racine du dépôt :

```bash
docker compose up -d --wait
dotnet run --project src/RepairIT.SalesService --launch-profile http
```

Ouvrir ensuite http://localhost:5103/swagger.
PostgreSQL suffit pour tester cette API : en V3, elle n'appelle pas encore les autres services.
Les migrations sont appliquées automatiquement au démarrage et 10 ventes de démonstration
sont ajoutées si la table est vide. Leur date dépend de la première initialisation.

Pour arrêter PostgreSQL : `docker compose down` (les données sont gardées dans un volume Docker).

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
| Ventes | http://localhost:5103/swagger |
| Utilisateurs | http://localhost:5104/swagger |
| Clients | http://localhost:5105/swagger |

## Lancer les tests

```bash
dotnet test
```

Les tests n'ont pas besoin de PostgreSQL : ils utilisent EF Core InMemory et Moq.

La CI (GitHub Actions) lance la compilation et les tests à chaque push et à chaque pull request,
puis calcule la couverture de code (minimum 50 %). Le rapport est visible dans l'onglet *Actions*.

## Les routes de l'API

Toutes ces routes peuvent être testées depuis Swagger (voir plus haut).
Des exemples de requêtes sont aussi dans les fichiers `.http` de chaque projet.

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

### Clients – `http://localhost:5105`

| Méthode | Route | Description | Réponses |
|---|---|---|---|
| GET | `/api/clients` | Liste des clients (triés par nom puis prénom) | 200 |
| GET | `/api/clients/{id}` | Un client | 200, 404 |
| POST | `/api/clients` | Ajouter un client | 201, 400 |
| PUT | `/api/clients/{id}` | Modifier un client | 200, 400, 404 |
| GET | `/api/clients/export` | Télécharger tous les clients en CSV (`clients.csv`) | 200 |

Exemple de corps pour POST / PUT (l'email et l'adresse sont facultatifs) :

```json
{
  "nom": "Durand",
  "prenom": "Lucas",
  "telephone": "0612345678",
  "email": "lucas.durand@mail.fr",
  "adressePostale": "10 rue de Paris, 75001 Paris"
}
```

Le fichier CSV utilise `;` comme séparateur, pour qu'il s'ouvre directement dans Excel.

### Réparations – `http://localhost:5102`

| Méthode | Route | Description | Réponses |
|---|---|---|---|
| GET | `/api/reparations` | Liste des réparations (la plus récente en premier) | 200 |
| GET | `/api/reparations/{id}` | Une réparation | 200, 404 |
| POST | `/api/reparations` | Enregistrer une réparation | 201, 400 |
| PUT | `/api/reparations/{id}/statut` | Changer le statut | 200, 400, 404 |
| PUT | `/api/reparations/{id}/cloturer` | Clôturer la réparation | 200, 400, 404 |

Exemple de corps pour POST (la réparation commence en `EnAttente`, avec la date de dépôt d'aujourd'hui) :

```json
{
  "typeReparation": "ChangementEcran",
  "description": "Écran cassé, ne s'allume plus",
  "clientId": 1,
  "ordinateurId": 2,
  "utilisateurId": 2
}
```

Changer le statut :

```json
{ "statut": "EnCours" }
```

Clôturer (le montant doit être plus grand que 0) : le statut passe à `Termine` et la date de clôture
est remplie. Une réparation déjà clôturée renvoie 400.

```json
{ "montant": 89.90 }
```


### Ventes et tableau de bord – `http://localhost:5103`

| Méthode | Route | Description | Réponses |
|---|---|---|---|
| GET | `/api/ventes` | Historique des ventes, de la plus récente à la plus ancienne | 200 |
| GET | `/api/ventes/{id}` | Détail d'une vente | 200, 404 |
| POST | `/api/ventes` | Enregistrer une vente | 201, 400 |
| GET | `/api/ventes/chiffre-affaires` | Chiffre d'affaires total et détail par mois | 200 |
| GET | `/api/ventes/chiffre-affaires/export` | Télécharger `chiffre-affaires.csv` | 200 |
| GET | `/api/ventes/top-produits?nombre=5` | Classement des ordinateurs les plus vendus | 200, 400 |
| GET | `/api/ventes/top-produits/export?nombre=5` | Télécharger `top-produits.csv` | 200, 400 |
| GET | `/api/ventes/statistiques` | Indicateurs globaux et du mois courant | 200 |

Le paramètre `nombre` vaut 5 par défaut et doit être un entier strictement positif,
pour le classement JSON comme pour son export CSV.
Le classement utilise le nombre de ventes décroissant, puis le total décroissant en cas
d'égalité, puis l'identifiant de l'ordinateur croissant.

#### Enregistrer une vente

Corps de la requête `POST /api/ventes` :

```json
{
  "montant": 500.00,
  "clientId": 1,
  "utilisateurId": 1,
  "ordinateurId": 1
}
```

Le montant doit être strictement supérieur à 0 et les trois identifiants doivent être
strictement positifs. L'identifiant de la vente et sa date UTC sont générés automatiquement.

Exemple de réponse `201 Created` (identifiant et date illustratifs) :

```json
{
  "id": 3,
  "dateVente": "2026-12-18T10:00:00Z",
  "montant": 500.00,
  "clientId": 1,
  "utilisateurId": 1,
  "ordinateurId": 1
}
```

L'en-tête `Location` donne l'adresse permettant de retrouver la vente.
En V3, le service valide les valeurs reçues, mais ne vérifie pas encore l'existence
du client, du gestionnaire ou de l'ordinateur auprès des autres API.
L'enregistrement d'une vente ne modifie pas encore le stock du catalogue ;
cette communication entre services est prévue en V4.

#### Chiffre d'affaires

`GET /api/ventes/chiffre-affaires` renvoie un `ChiffreAffairesDto` :
`total` contient le chiffre d'affaires global et `parMois` contient les
`ChiffreAffairesMoisDto` (année, mois, nombre de ventes et total du mois).

Les trois exemples de tableau de bord ci-dessous utilisent un jeu fictif de trois ventes
de 500 € : une en novembre 2026 et deux en décembre 2026. Deux concernent l'ordinateur 1,
une concerne l'ordinateur 2. Les résultats réels dépendent des ventes enregistrées.

```json
{
  "total": 1500.00,
  "parMois": [
    {
      "annee": 2026,
      "mois": 11,
      "nombreVentes": 1,
      "total": 500.00
    },
    {
      "annee": 2026,
      "mois": 12,
      "nombreVentes": 2,
      "total": 1000.00
    }
  ]
}
```

Les mois sont triés chronologiquement et seuls les mois contenant des ventes apparaissent.
Les calculs utilisent les montants enregistrés dans les ventes.

#### Top des produits

Exemple de réponse à `GET /api/ventes/top-produits?nombre=5` pour ce même jeu de données :

```json
[
  {
    "ordinateurId": 1,
    "nombreVentes": 2,
    "total": 1000.00
  },
  {
    "ordinateurId": 2,
    "nombreVentes": 1,
    "total": 500.00
  }
]
```

Il y a ici deux ordinateurs distincts : demander un maximum de cinq produits renvoie donc
deux éléments. Le résultat contient leurs identifiants, leur nombre de ventes et leur total.

#### Statistiques

Exemple de réponse à `GET /api/ventes/statistiques` pour ce même jeu de données,
si le mois courant en UTC est décembre 2026 :

```json
{
  "nombreVentes": 3,
  "chiffreAffairesTotal": 1500.00,
  "panierMoyen": 500.00,
  "ventesDuMois": 2,
  "chiffreAffairesDuMois": 1000.00
}
```

Le panier moyen correspond au chiffre d'affaires total divisé par le nombre de ventes,
sans arrondi imposé dans le service.
Si la table est vide, les statistiques valent zéro, `parMois` et le classement sont vides.

#### Exports CSV

- `GET /api/ventes/chiffre-affaires/export` télécharge `chiffre-affaires.csv`,
  avec les colonnes `Annee;Mois;NombreVentes;Total` et une dernière ligne `TOTAL`.
- `GET /api/ventes/top-produits/export?nombre=5` télécharge `top-produits.csv`,
  avec les colonnes `OrdinateurId;NombreVentes;Total`.
- Les fichiers utilisent le séparateur `;`, un encodage UTF-8 avec BOM et
  la virgule comme séparateur décimal, pour faciliter leur ouverture dans Excel.

#### Vérifier la V3 dans Swagger

1. Ouvrir http://localhost:5103/swagger et exécuter `GET /api/ventes`.
2. Exécuter `GET /api/ventes/statistiques` et relever le nombre de ventes et le CA total.
3. Exécuter `POST /api/ventes` avec le JSON de création ci-dessus : la réponse doit être `201`.
4. Relancer les statistiques : le nombre de ventes doit augmenter de 1 et le CA total de 500 €.
5. Tester le CA mensuel et le top des produits, puis télécharger les deux CSV et les ouvrir dans Excel.
6. Essayer un montant égal à 0 ou `GET /api/ventes/top-produits?nombre=0` : la réponse doit être `400`.

Si la base contient uniquement les 10 ventes de démonstration, avant tout ajout :
le CA total est de 9344,86 € et le panier moyen de 934,486 €.
La répartition mensuelle dépend des dates auxquelles les données ont été initialisées.

