# NavigationApp - GPS Navigation Application

A .NET MAUI mobile application for GPS navigation, point capture, and field data collection.

## Features

### Navigation

- **Navigate to Point** - Direction arrow pointing to saved destinations
- **Real-time Speed** - Current velocity display in km/h
- **Distance Tracking** - Distance to destination (auto-switches m/km)
- **Bearing Display** - Compass bearing to target

### GPS Data Capture

- **Coordinates** - Latitude, longitude, altitude, accuracy
- **Offline Storage** - SQLite database
- **Photo Attachment** - Camera integration
- **Auto-refresh** - 5-minute GPS refresh interval
- **CSV Export** - Export captured points

### User Interface

- Dark theme for outdoor use
- Compass rose with magnetometer
- Topographic background pattern
- Pulsing status indicators

## Technology Stack

- .NET 9.0 MAUI
- SQLite
- C# / XAML

## Build Commands

- .NET 9.0 SDK or later
- Visual Studio 2022 with MAUI workload
- Android SDK (for Android builds)

## Building the Project

### Debug Build

```bash
# Debug
dotnet build -f net9.0-android
```

# Release APK
dotnet publish -f net9.0-android -c Release
```

APK location: `bin/Release/net9.0-android/publish/com.companyname.navigationapp-Signed.apk`

```
bin/Release/net9.0-android/publish/com.companyname.navigationapp-Signed.apk
```

## Project Structure

```
NavigationApp/
├── MainPage.xaml/.cs           # Dashboard with GPS/speed/compass
├── ManageTripsPage.xaml/.cs    # Saved points list
├── NavigationModePage.xaml/.cs # Navigate-to-point mode
├── Models/TripRecord.cs        # Data model
├── Services/DatabaseService.cs # SQLite operations
├── Converters/                 # Value converters
├── Resources/                  # Images, fonts, icons
└── Platforms/Android/          # Android config
```

## Permissions

- ACCESS_FINE_LOCATION
- ACCESS_COARSE_LOCATION
- CAMERA
- READ_EXTERNAL_STORAGE
- WRITE_EXTERNAL_STORAGE

## Database Schema

| Column    | Type    | Description           |
| --------- | ------- | --------------------- |
| Id        | INTEGER | Primary key           |
| Latitude  | REAL    | GPS latitude          |
| Longitude | REAL    | GPS longitude         |
| Accuracy  | REAL    | Accuracy in meters    |
| Altitude  | REAL    | Elevation in meters   |
| Timestamp | TEXT    | Capture date/time     |
| ImagePath | TEXT    | Photo path (optional) |

## Usage

1. Launch app and allow location permissions
2. View GPS data on main dashboard
3. Tap "CAPTURE POINT" to save location
4. Go to "Manage Sites" to view saved points
5. Tap "NAV" to navigate to a saved point
6. Export data to CSV as needed

## License

Educational and personal use.
