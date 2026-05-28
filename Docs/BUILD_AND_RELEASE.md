# Build And Release

## Local Setup

```bash
dotnet --version
dotnet workload list
dotnet workload install maui
dotnet restore NavigationApp.sln
```

## Android

```bash
dotnet build NavigationApp.csproj -f net9.0-android
dotnet publish NavigationApp.csproj -f net9.0-android -c Release
```

## Windows

```bash
dotnet build NavigationApp.csproj -f net9.0-windows10.0.19041.0
```

## Before Publishing To GitHub

- Do not commit `bin/`, `obj/`, `.vs/`, `*.user`, APK/AAB files, or SQLite databases.
- Keep course submission documents in `Docs/assignment/` locally; that folder is ignored.
- Confirm `Platforms/Android/AndroidManifest.xml` includes required location and camera permissions.
