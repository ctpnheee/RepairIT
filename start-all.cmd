@echo off
rem Lance tous les projets RepairIT, chacun dans sa propre fenêtre.

rem On se place dans le dossier du script, comme ça le double-clic marche de partout
cd /d "%~dp0"

rem On démarre PostgreSQL et on attend qu'il soit prêt, sinon les API plantent au démarrage
docker compose up -d --wait
if errorlevel 1 (
    echo PostgreSQL n'a pas demarre. Docker Desktop est bien lance ?
    pause
    exit /b 1
)

rem On compile une seule fois avant : si chaque projet compile en même temps,
rem ils se bloquent sur le projet Shared qu'ils utilisent tous
dotnet build RepairIT.sln
if errorlevel 1 (
    echo La compilation a echoue, rien n'a ete lance.
    pause
    exit /b 1
)

start "Catalog - 5101" dotnet run --no-build --project src\RepairIT.CatalogService
start "Repair - 5102" dotnet run --no-build --project src\RepairIT.RepairService
start "Sales - 5103" dotnet run --no-build --project src\RepairIT.SalesService
start "Authentification - 5104" dotnet run --no-build --project src\RepairIT.AuthentificationService
start "Customer - 5105" dotnet run --no-build --project src\RepairIT.CustomerService
start "Client - 5000" dotnet run --no-build --project src\RepairIT.Client

echo Tout est lance. Le site est sur http://localhost:5000
pause
