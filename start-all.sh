#!/bin/bash
# Lance tous les projets RepairIT sur Mac / Linux (même idée que start-all.cmd sur Windows).
# Ctrl+C arrête tous les projets d'un coup.

# On se place dans le dossier du script, comme ça il marche de partout
cd "$(dirname "$0")"

# On démarre PostgreSQL et on attend qu'il soit prêt, sinon les API plantent au démarrage
docker compose up -d --wait || exit 1

# On compile une seule fois avant, sinon les projets se bloquent sur Shared
dotnet build RepairIT.sln || exit 1

# Quand on fait Ctrl+C, on arrête aussi tous les projets lancés en arrière-plan
trap 'kill $(jobs -p) 2>/dev/null' EXIT

dotnet run --no-build --project src/RepairIT.CatalogService &
dotnet run --no-build --project src/RepairIT.RepairService &
dotnet run --no-build --project src/RepairIT.SalesService &
dotnet run --no-build --project src/RepairIT.AuthentificationService &
dotnet run --no-build --project src/RepairIT.CustomerService &
dotnet run --no-build --project src/RepairIT.Client &

echo "Tout est lancé. Le site est sur http://localhost:5000 (Ctrl+C pour tout arrêter, PostgreSQL reste allumé)"
wait
