# Billetsystem – Det Kongelige Lille Teater

Angular + ASP.NET Core (.NET 10) + SQL Server i Docker.

## Start
1. `.env` med `SA_PASSWORD=...` (ikke i Git)
2. `docker compose up -d`
3. `backend/Teater.Api`: user secrets `ConnectionStrings:Default`
4. `dotnet ef database update`
5. `dotnet run` (http://localhost:5104)
6. `frontend`: `npm install`, `ng serve` (http://localhost:4200)

## Login
`birthe` / `Teater2026!` (Admin)

## Test
`backend/Teater.Tests`: `dotnet test`