# NavigationApp

.NET MAUI field-navigation app for capturing GPS points, attaching photos, storing records offline, and navigating back to saved locations.

## Features

- Live latitude, longitude, altitude, GPS accuracy, heading, speed, timestamp, and connectivity display
- Offline SQLite storage for captured survey points
- Point ID validation before saving records
- Optional camera/gallery photo attachment per point
- Saved-points management with image preview, map launch, delete, and CSV export
- Navigate-to-point mode with distance, bearing, speed, and compass arrow
- Android, iOS, Mac Catalyst, and Windows MAUI targets

## Project Layout

```text
NavigationApp/
|-- MainPage.xaml(.cs)             # GPS dashboard and point capture
|-- ManageTripsPage.xaml(.cs)      # Saved points, export, map, delete
|-- NavigationModePage.xaml(.cs)   # Navigate-to-saved-point mode
|-- Models/
|   `-- TripRecord.cs              # SQLite entity
|-- Services/
|   `-- DatabaseService.cs         # SQLite access
|-- Converters/
|   `-- StringVisibilityConverters.cs
|-- Resources/                     # Images, fonts, styles, icons
|-- Platforms/                     # Platform manifests and startup code
|-- Docs/                          # Technical and release notes
|-- NavigationApp.csproj
`-- NavigationApp.sln
```

## Requirements

- .NET SDK 9 or newer
- MAUI workload installed
- Android SDK/emulator for Android builds, or a physical Android device

Install/repair MAUI workload:

```bash
dotnet workload install maui
```

## Build

Android debug build:

```bash
dotnet build NavigationApp.csproj -f net9.0-android
```

Android release package:

```bash
dotnet publish NavigationApp.csproj -f net9.0-android -c Release
```

Windows build:

```bash
dotnet build NavigationApp.csproj -f net9.0-windows10.0.19041.0
```

## Permissions

Android uses:

- `ACCESS_FINE_LOCATION`
- `ACCESS_COARSE_LOCATION`
- `ACCESS_NETWORK_STATE`
- `INTERNET`
- `CAMERA`
- `READ_MEDIA_IMAGES`

Older storage permissions are also present for compatibility with older Android targets.

## Data Model

| Column | Type | Description |
| --- | --- | --- |
| `Id` | Integer | Primary key |
| `TripId` | Text | User-defined point ID |
| `Latitude` | Real | GPS latitude |
| `Longitude` | Real | GPS longitude |
| `Accuracy` | Real nullable | Horizontal accuracy in meters |
| `Altitude` | Real nullable | Altitude in meters |
| `Timestamp` | DateTime | Capture timestamp |
| `Description` | Text | Optional note |
| `TimeZone` | Text | Local UTC offset |
| `ImagePath` | Text | Optional local photo path |

## Publish Hygiene

The repository ignores build outputs, IDE folders, local databases, app packages, user files, and assignment artifacts. Keep `bin/`, `obj/`, `.vs/`, `*.user`, generated APK/AAB files, and local SQLite databases out of commits.
