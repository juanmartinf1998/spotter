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

### Testing on a physical phone

The app finds the API on the same machine that serves the Expo bundle, so the
API has to listen on your local network:

```bash
dotnet run --project api/Spotter.Api --launch-profile lan
```

Your phone and computer must be on the same Wi-Fi, and Windows Firewall must allow
port 5183. To point the app somewhere else, set `EXPO_PUBLIC_API_URL` in `mobile/.env`.

## Google Maps

The Explore map uses Google Maps through `react-native-maps`. The key is read from an
environment variable and never committed.

1. In the [Google Cloud console](https://console.cloud.google.com/), create a project and link a billing account.
2. Enable **Maps SDK for Android** and **Maps SDK for iOS**.
3. Create an API key and restrict it to those two APIs.
4. Copy `mobile/.env.example` to `mobile/.env.local` and set `GOOGLE_MAPS_API_KEY`.
5. Build a development client, since Expo Go can't load the key:

```bash
cd mobile
npx expo run:android        # needs Android Studio, or
npx eas-cli@latest build --profile development --platform android
```

On web the map is hidden and Explore shows the list only.

## Tests

```bash
docker compose up -d   # tests run against the real database
dotnet test
```

## Auth

The API issues its own JWTs. Development uses the key in `appsettings.Development.json`;
in any other environment set a long random key with the `Jwt__SigningKey` environment variable.
On the phone the token lives in SecureStore; on web, in `localStorage`.

## Database migrations

```bash
dotnet tool install --global dotnet-ef --version 10.*
dotnet ef migrations add <Name> --project api/Spotter.Api -o Data/Migrations
```

## Status
🚧 In development. MVP planned for March 2027.
