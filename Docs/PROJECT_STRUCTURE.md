# Project Structure

NavigationApp keeps the default single-project .NET MAUI shape so platform assets and resources remain where MAUI expects them.

```text
NavigationApp/
|-- Models/          # SQLite entities
|-- Services/        # Persistence and platform-independent services
|-- Converters/      # XAML value converters
|-- Resources/       # App icon, splash, images, fonts, and styles
|-- Platforms/       # Android, iOS, Mac Catalyst, and Windows code
|-- Docs/            # Technical notes and build guidance
`-- *.xaml(.cs)      # Page views and code-behind
```

## Current Pages

- `MainPage` is the dashboard and point-capture workflow.
- `ManageTripsPage` lists saved points and handles image preview, map launch, delete, and export.
- `NavigationModePage` provides distance and bearing guidance to a selected saved point.

## Local-Only Folders

- `bin/`, `obj/`, and `.vs/` are build or IDE outputs.
- `Docs/assignment/` is for coursework submission artifacts that should not be part of the public project repo.
