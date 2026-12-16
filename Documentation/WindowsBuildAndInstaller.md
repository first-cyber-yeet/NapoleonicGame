# Windows Build and Installer

## What this produces

The Windows package workflow builds the current Godot .NET application for **Windows x86_64** and wraps the exported application in a per-user Inno Setup installer:

- Installer: `NapoleonicConquest-Setup-<version>.exe`
- Default installation directory: `%LOCALAPPDATA%\Programs\Napoleonic Conquest`
- Start Menu shortcut, optional Desktop shortcut and normal Windows uninstallation.
- No administrator rights are required for the default per-user installation.

This is an early-development build. At the current project stage the native application contains the main menu and polygon-map QA viewer; it is not yet the full strategic campaign or animated battle game.

## Build pipeline

The workflow `.github/workflows/build-windows-installer.yml`:

1. Installs the .NET 10 SDK and Python GIS dependencies.
2. Rebuilds the pinned Natural Earth source layer and validates the polygon/adjacency data.
3. Generates the simplified Godot display map and stages it as `Data/Maps/godot-regions.geojson` for resource export.
4. Downloads the matching official Godot 4.8 .NET Windows editor and .NET export templates.
5. Builds the C# solution and performs a headless Godot import/managed build.
6. Exports the `Windows Desktop` x86_64 preset with the resource pack embedded.
7. Runs a headless smoke launch of the exported executable.
8. Packages all exported runtime files (including the Godot .NET data directory) with Inno Setup.
9. Installs the generated setup silently into a temporary directory, launches the installed executable headlessly, runs the uninstaller and verifies that the application executable is removed.
10. Uploads the installer as a GitHub Actions artifact. Pushing a version tag `vX.Y.Z` also attaches the installer to a GitHub Release.

The export uses a .NET-enabled Godot build because this project contains C# scripts. Godot 4.8 requires .NET 10 or later. Export templates must match the installed engine version and .NET flavour.

## Download

For branch/manual builds, download the artifact named **NapoleonicConquest-Windows-Installer** from a successful [Build Windows Installer workflow](../.github/workflows/build-windows-installer.yml). The packaging pipeline checks export, launch, silent installation and silent uninstallation.

For a versioned release, download the installer attached to the GitHub Release created from a `vX.Y.Z` tag.

## Build locally

Requirements: Windows x86_64, Godot 4.8 .NET build, matching Godot 4.8 .NET export templates, .NET 10 SDK, Python 3.12 and Inno Setup 6.

Generate the map resource first:

```powershell
python -m pip install -r Tools/GeoImport/requirements.txt
python Tools/GeoImport/import_natural_earth.py
python Tools/GeoImport/validate_polygon_map.py
python Tools/GeoImport/audit_game_regions.py
python Tools/GeoImport/simplify_for_godot.py
Copy-Item build/godot-regions.geojson Data/Maps/godot-regions.geojson -Force
```

Then build and export:

```powershell
dotnet restore NapoleonicConquest.sln
dotnet build NapoleonicConquest.sln --configuration Release
godot --headless --editor --path . --import
godot --headless --editor --path . --build-solutions --quit
godot --headless --path . --export-release "Windows Desktop" build/windows/NapoleonicConquest.exe
```

Finally, compile `Installer/NapoleonicConquest.iss` with Inno Setup 6 and define `AppVersion`, for example:

```powershell
ISCC.exe /DAppVersion=0.1.0-alpha Installer/NapoleonicConquest.iss
```

## Important distribution notes

- The installer is currently unsigned because the project has no code-signing certificate. Windows SmartScreen may therefore show an unknown-publisher warning. Do not treat the absence of a signature as proof of malware or as proof of safety; use only builds from the project's own GitHub Actions/Release.
- The package is for 64-bit Windows on x86_64. Windows ARM is not built by this preset.
- The installer includes the exported Godot .NET runtime/data files. End users do not need the Godot editor or .NET SDK to run the exported build.
- The map resource is generated from the pinned Natural Earth archive during packaging and is included in the exported application. Its modern administrative geometry is a QA base, not verified 1800 political borders.
- The application has not been declared production-ready. Gameplay systems not yet implemented in Godot remain out of scope for this installer.
