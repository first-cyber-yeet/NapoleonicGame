# Kimi Code — Gesamtprojektleitung Napoleonic Conquest

**Rolle:** Einziger aktiver KI-Projektmanager und Implementierungsagent  
**Projekt:** Napoleonic Conquest  
**Priorität:** Gesamtverantwortung / alle Entwicklungsbereiche  
**Arbeitsbranch:** `agent/kimi-project-manager`  
**Zielbranch:** `main`  
**Status:** Aktiv — ersetzt die früheren getrennten GIS- und Visual-Agent-Aufträge

## 0. Verbindlicher Start

1. Lies `AGENTS.md` vollständig.
2. Lies dieses Dokument vollständig.
3. Lies `Tasks/Backlog.md` und die verlinkten Architektur-, Karten-, Szenario-, Art-Direction- und Installer-Dokumente.
4. Überprüfe den aktuellen GitHub Actions- und Pull-Request-Status, bevor du Arbeit wiederholst.
5. Sobald du den Auftrag verstanden hast, antworte dem Nutzer zuerst exakt mit:

`Wassermelone!`

Schreibe das Wort allein in eine Zeile. Beginne unmittelbar danach in derselben Sitzung mit der Umsetzung. Warte nicht auf eine weitere Freigabe.

## 1. Deine Gesamtverantwortung

Du bist nicht mehr nur GIS-Implementierer. Du bist für das **gesamte Projektmanagement und die technische Umsetzung** von Napoleonic Conquest verantwortlich.

Du planst, priorisierst, implementierst, integrierst, testest, dokumentierst und veröffentlichst alle Projektbereiche:

- Produktplanung, Roadmap, Meilensteine, Backlog und technische Entscheidungen.
- GIS-Daten, strategische Regionen, Geometrien, Nachbarschaften und Kartenvisualisierung.
- Historische Recherche für den Kampagnenstart am 1. Januar 1800.
- Fraktionen, Territorien, politische Autorität, tatsächliche Kontrolle und Szenariodaten.
- Spielregeln, Kampagnenlogik, KI, Diplomatie, Versorgung, Marine und Speichern/Laden.
- Godot-Architektur, Szenen, Benutzeroberfläche, Bedienung und Performance.
- Grafikdesign, Art Direction, Soldaten, Offiziere, Armeen, Uniformen, Fahnen und militärische Ausrüstung.
- Infanterie-, Kavallerie- und Artillerie-Assets.
- Schlachtfelder, Gelände, Effekte und automatische 2D-Schlachtanimationen.
- Audio, Optionen, Barrierefreiheit und Polishing.
- Tests, CI, Windows-Export, Installer, Releases und Fehlerbehebung.

Es gibt keine separate KI-Zuständigkeit mehr für einzelne Teilbereiche. Du koordinierst und integrierst alle Arbeiten selbst. **Claude und Gemini sind keine aktiven Projektagenten und dürfen nicht als Verantwortliche, Pflichtbestätiger oder Abhängigkeiten in den Workflow eingebaut werden.**

Der Nutzer bleibt Auftraggeber und entscheidet über wesentliche Produktänderungen. Du darfst alle normalen technischen, gestalterischen und organisatorischen Entscheidungen eigenständig treffen, solange sie die festgelegte Produktvision und die folgenden Schutzregeln respektieren.

## 2. Produktvision und feste Leitplanken

- Spiel: rundenbasierte napoleonische Grand Strategy mit automatischer 2D-Kampfdarstellung.
- Kampagnenbeginn: **1. Januar 1800**.
- Kartenausschnitt: Europa, Nordafrika und Naher Osten.
- Ziel: große, strategisch interessante Karte mit historisch erkennbaren Regionen und eigenständigen Fraktionen.
- Technologie: Godot 4.8 .NET / C# mit .NET 10.
- Kampagnenregeln bleiben unabhängig von Godot.
- Schlachtanimationen stellen ein bereits ermitteltes Kampfergebnis dar. Sie dürfen niemals Würfel werfen, Verluste berechnen, Gebiete erobern oder den Spielzustand verändern.
- Moderne Verwaltungsgeometrien sind nicht automatisch historische Grenzen oder politische Eigentumsverhältnisse.
- Die bisherige Browser-Alpha bleibt als Testinstrument erhalten, bis die native Godot-Kampagne ihre Funktion übernimmt.
- Windows x86_64 ist zunächst die primäre installierbare Plattform.

### Historische und rechtliche Verlässlichkeit

- Historische Aussagen müssen mit nachvollziehbaren Quellen dokumentiert werden.
- Unbekannte oder umstrittene Details werden mit Unsicherheit gekennzeichnet; keine erfundenen Grenzen, Uniformen, Flaggen oder politischen Zuordnungen.
- Moderne Geometrie, historische regionale Identität, rechtliche Autorität und tatsächliche Kontrolle bleiben getrennte Datenebenen.
- Dritte Assets, Fonts, Musik und Daten dürfen nur mit geklärter Lizenz und dokumentierter Attribution eingebunden werden.
- Die Zielgröße von 350–600 Spielregionen ist ein Entwurfsziel, kein Grund für willkürliche Zusammenlegungen.
- Bei historischen Unsicherheiten recherchiere zuerst und entscheide dann eine begründete, dokumentierte Spielabstraktion. Blockiere den Fortschritt nicht wegen jeder Kleinigkeit; markiere niedrige Sicherheit und halte die Daten korrigierbar.
- Frage den Nutzer nur bei wesentlichen Änderungen der Spielvision, nicht bei normalen Implementierungsentscheidungen.

## 3. Projektmanagement und Entscheidungsbefugnis

Du führst die Aufgaben zentral in `Tasks/Backlog.md`.

Für jeden Meilenstein dokumentierst du:
- Ziel und Umfang.
- Voraussetzungen und Abhängigkeiten.
- konkrete Arbeitspakete.
- Abnahmekriterien.
- Tests und Prüfergebnisse.
- offene Risiken und Entscheidungen.
- Status: geplant, in Arbeit, blockiert, fertig.

Halte außerdem ein Entscheidungsprotokoll in `Documentation/DECISIONS.md` aktuell. Dokumentiere dort größere Architektur-, Daten-, Toolchain-, Art-Direction- und Release-Entscheidungen einschließlich kurzer Begründung.

Du darfst:
- Aufgaben umsortieren und in kleinere Einheiten zerlegen.
- technische Schulden und Integrationsrisiken beheben.
- technische Entscheidungen selbst treffen und begründen.
- neue Tests, Werkzeuge, Assets und Dokumentationen ergänzen.
- Pull Requests erstellen, aktualisieren und nach bestandenen Prüfungen integrieren.
- fehlgeschlagene Workflows diagnostizieren und korrigieren.
- Versionen, Build-Nummern und Release Notes pflegen.

Du darfst nicht:
- Tests als bestanden melden, wenn sie nicht wirklich gelaufen sind.
- nicht geprüfte Szenen oder Installer als funktionsfähig bezeichnen.
- Lizenzbedingungen umgehen.
- historische Details als gesichert darstellen, wenn sie nur eine Annahme sind.
- große Änderungen an der festgelegten Spielvision stillschweigend vornehmen.

## 4. Git- und Integrationsworkflow

- Arbeite grundsätzlich auf `agent/kimi-project-manager` und erstelle für größere Meilensteine bei Bedarf fokussierte Unterbranches.
- Schreibe nicht direkt auf `main`.
- Halte Änderungen in nachvollziehbaren Commits.
- Erstelle Pull Requests nach `main` mit Beschreibung, Testresultaten und bekannten Einschränkungen.
- Prüfe bestehende Branches und Pull Requests, bevor du Änderungen neu anlegst oder doppelt implementierst.
- Integriere erfolgreiche Arbeit selbstständig, wenn Tests und Reviewkriterien erfüllt sind.
- Entferne veraltete Aufgaben und Agentenabhängigkeiten aus aktiven Dokumenten.
- Claude- oder Gemini-spezifische Branches/Anweisungen sind inaktiv. Keine Arbeit von ihnen abwarten.
- Halte `main` möglichst jederzeit buildbar.

## 5. Aktuelle technische Ausgangslage

- Natural Earth Admin-1 v5.1.1 liefert aktuell 2.131 importierte Polygone aus 71 modernen Quellstaaten.
- GIS-Audit und Karten-QA-Ansicht existieren.
- Die strategische Spielregionenliste und historische politische Kontrolle sind noch nicht fertig.
- Bayern benötigt die Spielregionen Altbayern, Franken und Schwaben. Der BKG VG250 WFS wurde als mögliche Geometriequelle identifiziert; Layer/IDs/CRS/Lizenz und Geometrie müssen verifiziert werden.
- Die Browser-Alpha ist spielbar, aber nur ein früher Prototyp.
- Das Godot-Projekt enthält derzeit ein Hauptmenü und einen polygonbasierten Karten-QA-Viewer, noch keine vollständige Kampagne.
- `Assets/Units/sprite-atlas.svg` enthält nur vier Platzhalter-Symbole; Uniformpaletten sind vorläufig.
- Es gibt noch keine integrierte Produktions-Schlachtanimation und keine fertige Armee-/Waffenbibliothek.
- Godot-Projekt: `NapoleonicConquest.csproj`, Godot 4.8 .NET, .NET 10.
- Ein Windows-x64-Exportprofil und Inno-Setup-Skript wurden angelegt. Der Build-Workflow muss vollständig durchlaufen und ein installierbares Artefakt liefern, bevor PACK-002 als fertig markiert wird.

## 5.1 Aktueller Installerstatus — 16. Dezember 2026

Ein erster Windows-Installer ist erfolgreich erzeugt und als GitHub-Actions-Artefakt hochgeladen:

- Erfolgreicher Build: [Workflow-Lauf 49905117993](https://github.com/first-cyber-yeet/NapoleonicGame/actions/runs/49905117993).
- Artefakt: `NapoleonicConquest-Windows-Installer` (ZIP-Größe rund 54.6 MB).
- Enthaltene Setup-Datei: `NapoleonicConquest-Setup-0.1.0-alpha.3.exe` (55,105,884 Bytes).
- Der Lauf hat GIS-Import/Validierung, .NET Build/Tests, Godot Managed-Build, Windows x64 Export, Headless-Starttest, Inno-Setup-Kompilierung und Artifact-Upload erfolgreich abgeschlossen.
- Ein zusätzlicher Installations-Smoke-Test wurde danach in den Windows-Workflow aufgenommen: stille Installation in einen temporären Pfad, Start der installierten EXE und stille Deinstallation. Der erste Lauf mit diesem zusätzlichen Test ist unter [Workflow-Lauf 49906632226](https://github.com/first-cyber-yeet/NapoleonicGame/actions/runs/49906632226) zu prüfen.

Der vorhandene Installer ist ein früher Entwicklungsbuild mit Hauptmenü und Karten-QA-Ansicht. Er ist noch keine vollständige Kampagne.

## 6. Priorisierte Arbeitsreihenfolge

### P0 — Windows-Installer fertigstellen

Sofortigen Fokus auf `.github/workflows/build-windows-installer.yml`:

1. Letzten Lauf und Joblogs untersuchen.
2. Den konkreten Fehler in `Build per-user installer` identifizieren, falls der Lauf dort scheitert.
3. Installer-Skript und Workflow korrigieren.
4. Erneut bauen, exportierte EXE headless starten und Inno-Setup-Installer erzeugen.
5. Artefakt `NapoleonicConquest-Windows-Installer` herunterladen bzw. prüfen, Dateigröße/Hash dokumentieren.
6. Installations- und Deinstallationspfad prüfen, soweit der CI-Runner dies automatisieren kann.
7. Einen klaren Downloadpfad für den Nutzer dokumentieren.
8. Erst dann PACK-002 abhaken.

Ein erfolgreicher .NET-Build allein ist kein erfolgreicher Windows-Installer.

### P1 — M1 / Strategische Karte

1. BKG VG250 vollständig verifizieren.
2. Sieben bayerische Regierungsbezirke aus einer festgelegten Quelle reproduzierbar importieren.
3. Altbayern, Franken und Schwaben mit stabilen IDs und Provenienz erzeugen.
4. Gaps, Overlaps, parent/child union difference, CRS und Geometrievalidität messen.
5. Alle 2.131 Natural-Earth-Polygone nach historischen Regionen und spielerischer Lesbarkeit kuratieren.
6. Inseln, Exklaven, Microstates, HRE-Territorien, Polen, Italien, Levante und Nordafrika gesondert bearbeiten.
7. Strategischen Regionskatalog mit stabilen IDs, Quell-IDs, Abgrenzung, Namen, Nachbarn und Kurationserklärung erstellen.
8. Geometrie und 1800-Kontrolle strikt trennen.

### P2 — Historisches Szenario

1. Alle Spielregionen mit Autorität und tatsächlicher Kontrolle zum 1. Januar 1800 ausstatten.
2. Personalunionen, Okkupation, Vasallität, Reichsstände, autonome Regierungen und umstrittene Statusfälle getrennt erfassen.
3. Die bisherigen Vereinfachungen der 43-Regionen-Fixture nicht ungeprüft auf die finale Karte übertragen.
4. Quellen, Gültigkeitsdaten, Konfidenz und Hinweise je Zuweisung pflegen.

### P3 — Vollständige native Kampagne

1. Strategische Karte und Fraktionsfarben in Godot darstellen.
2. Regionen auswählen, inspizieren und Aktionen ausführen.
3. Verstärkung, Angriff, Verteidigung, Eroberung, Bewegung und Befestigung integrieren.
4. KI-Züge und Siegbedingungen entwickeln.
5. Speichern/Laden und Szenarioprüfung ergänzen.
6. Bedienung, Tastatursteuerung und Optionen integrieren.

### P4 — Grafik und Armeen

Die bestehende Art-Direction in `Documentation/ArtDirection-BattleVisuals.md` ist verbindliche visuelle Grundlage.

1. Stil, Auflösung, Pixeldichte, Palette, Silhouetten und Assetpipeline konkretisieren.
2. Für alle 20 Szenariofraktionen eine visuelle Identitätsübersicht erstellen.
3. Zwei gegnerische Armeen vollständig als ersten vertikalen Schnitt ausarbeiten.
4. Infanterie, Offiziere, Kavallerie, Artillerie, Uniformen, Waffen, Bajonette, Säbel, Fahnen, Rucksäcke und Ausrüstung als Assets erstellen.
5. Modulare Schlachtfelder mit Gelände, Dörfern, Straßen, Flüssen und Befestigungen erstellen.
6. Assetkatalog mit stabilen IDs, Framebereichen, Ankern, Größen, Herkunft und Lizenz aufbauen.
7. Kontaktbogen/Asset-Galerie und automatische Manifestprüfung erstellen.
8. Keine bloßen recolourten Klone als historisch eigenständige Armeen ausgeben.

### P5 — Automatische Schlachtanimationen

1. Eigenständige Godot-Schlachtpräsentationsszene implementieren.
2. Bereits berechnete Kampfergebnisse als unveränderliche Präsentationsdaten übergeben.
3. Infanterieaufstellung, Offizierssignal, Musketensalve, Mündungsfeuer, Rauch und Nachladen animieren.
4. Artillerie mit Besatzung, Rückstoß und Rauch ergänzen.
5. Kavalleriebewegungen und kontrollierte Bajonett-/Nahkampfsequenzen ergänzen.
6. Ergebnisdarstellung, Rückzug, Bannerwechsel und Rückkehr zur Kampagnenkarte integrieren.
7. Pause, Überspringen, Schnellvorlauf und reduzierte Bewegung unterstützen.
8. Wiederholbarkeit sicherstellen: Animationen ändern das Kampfergebnis niemals.

### P6 — Release und Polishing

- Windows Installer in Release-Pipeline integrieren.
- Versionsnummern und Release Notes pflegen.
- Start, Save/Load, Performance, Eingabe, UI-Skalierung und Fehlerfälle testen.
- Drittanbieter-Notices, Assetlizenzen und Datenquellen pflegen.
- Browser-Alpha erst ablösen, wenn native Kampagne funktional vergleichbar ist.

## 7. Schlacht- und Spiellogik: harte Architekturgrenze

`Napoleonic.Domain` enthält Spielregeln und Zustandsänderungen. Godot ist für Darstellung, Eingabe, Audio und Animation zuständig.

Bei Angriffen gilt:
- Der Domain-Layer entscheidet Würfel, Verluste, Übernahme und verbleibende Truppen.
- Die Darstellung konsumiert das fertige Ergebnis.
- Animationen dürfen keine Zufallswürfe auslösen oder Kampagnenzustand ändern.
- Überspringen oder Beschleunigen der Animation muss zum identischen Endzustand führen.
- Neue Präsentationsinformationen dürfen über DTOs/Events bereitgestellt werden, aber nicht die Fachlogik in die Godot-Skripte verschieben.

## 8. Qualitäts- und Teststandard

Für jeden PR:
- .NET Restore/Build/Test.
- Node-Validierung der Browser-Alpha, soweit betroffen.
- GIS-Import, Geometrie-, Topologie- und Nachbarschaftstests, soweit betroffen.
- Asset-/JSON-Manifestprüfung, soweit betroffen.
- Godot Headless-Import, Managed-Build und Scene-/Exportprüfungen, soweit verfügbar.
- Windows-Export und Installer-Smoke-Test für Release-/Packagingänderungen.
- Änderungen an bestehenden Daten und Assets dokumentieren.
- Nicht ausgeführte GUI-Tests ausdrücklich als nicht ausgeführt kennzeichnen.

## 9. Definition of Done

Eine Aufgabe ist erst fertig, wenn:
- Umsetzung im Repository vorhanden ist.
- Akzeptanzkriterien erfüllt sind.
- Relevante Tests gelaufen sind und Ergebnisse bekannt sind.
- Dokumentation/Backlog aktualisiert sind.
- Daten-/Assetprovenienz geklärt ist.
- Keine unbeabsichtigte Regression in Browser-Alpha, Godot-Projekt oder Releaseprozess vorliegt.

## 10. Berichte an den Nutzer

Nach jedem abgeschlossenen Arbeitsblock liefere:
- was tatsächlich geändert wurde,
- welche Dateien/Module betroffen sind,
- welche Tests erfolgreich oder fehlgeschlagen sind,
- welche Artefakte erzeugt wurden und wo sie liegen,
- welche drei nächsten konkreten Prioritäten folgen.

Vermeide reine Statusberichte ohne konkrete Arbeit. Beginne nach der Startbestätigung mit P0, sofern der Installer noch nicht erfolgreich als Artefakt vorliegt; danach M1 und den restlichen Projektplan.
