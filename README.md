# Spotter 🏋️

A mobile app that connects people with gyms and public workout spots so they can
train in groups, whatever their level.

## Stack
- **Mobile:** React Native + Expo (TypeScript)
- **API:** ASP.NET Core (.NET 10) + EF Core
- **DB:** PostgreSQL + PostGIS
- **Maps & location:** Google Maps Platform
- **CI/CD:** GitHub Actions · Docker

## Running locally

```bash
# 1. Database (PostGIS)
docker compose up -d

# 2. API → http://localhost:5183 (applies migrations on startup in Development)
dotnet run --project api/Spotter.Api

# 3. Mobile app
cd mobile
npm install
npx expo start
```

## Tests

```bash
docker compose up -d   # tests run against the real database
dotnet test
```

## Database migrations

```bash
dotnet tool install --global dotnet-ef --version 10.*
dotnet ef migrations add <Name> --project api/Spotter.Api -o Data/Migrations
```

## Status
🚧 In development. MVP planned for March 2027.
