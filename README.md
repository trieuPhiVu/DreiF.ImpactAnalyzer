# DreiF.ImpactAnalyzer 🚀
[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat-square&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![EF Core](https://img.shields.io/badge/EF_Core-8.0-339933?style=flat-square&logo=dotnet&logoColor=white)](https://learn.microsoft.com/ef/core/)
[![ASP.NET MVC](https://img.shields.io/badge/ASP.NET_MVC-6DB33F?style=flat-square&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Tailwind CSS](https://img.shields.io/badge/Tailwind_CSS-38B2AC?style=flat-square&logo=tailwindcss&logoColor=white)](https://tailwindcss.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg?style=flat-square)](https://opensource.org/licenses/MIT)
[![Tests](https://img.shields.io/badge/Tests-Passing-success.svg?style=flat-square)](#-qualitätssicherung-testing)
> **Software Architecture Dependency Auditor** Ein automatisiertes System zur Analyse, Überwachung und Risikobewertung von Software-Architekturabhängigkeiten in komplexen Software-Systemen. Angetrieben von einer hochoptimierten Graph-Engine zur Erkennung zirkulärer Schleifen (Circular Dependencies) und zur Berechnung quantitativer Schadensradien (Blast Radius Analysis).

---

## 📌 Inhaltsverzeichnis

* [🚀 Hauptfunktionen (Core Features)](#hauptfunktionen)
* [🎨 Frontend / UI (In Entwicklung)](#frontend)
* [📂 Projektstruktur (Solution Layout)](#projektstruktur)
* [🧠 Kern-Algorithmus & Logik](#algorithmus)
* [📐 Systemarchitektur & Ablauf](#systemarchitektur)
* [🛠️ Tech Stack](#tech-stack)
* [⚙️ Startanleitung (Quick Start)](#startanleitung)
* [🧪 API-Dokumentation & Testbarkeit](#apidokumentation)

---

## <a id="hauptfunktionen"></a>🚀 Hauptfunktionen (Core Features)

- **🧠 Zyklenerkennung (Cycle Prevention):** Echtzeit-Sperre bei der Erstellung von Abhängigkeiten, die zu zirkulären Schleifen führen würden (`CreateDependency` mit integrierter Validierung).

- **📐 Blast Radius Metrik:** Automatische Identifikation von kritischen Knotenpunkten (Critical Hubs) und Berechnung des wirtschaftlichen Ausfallrisikos (`GlobalImpactPercent`).

- **🛡️ Impact-Aware Soft-Delete:** Intelligente Lösch-Orchestrierung von Software-Assets unter Berücksichtigung eingehender Abhängigkeiten.

- **🗄️ Automatisches Audit-Trail:** EF Core Interceptors erfassen nahtlos Metadaten, Benutzeraktionen und Zeitstempel bei jeder strukturellen Änderung.


---

## <a id="frontend"></a>🎨 Frontend / UI (In Entwicklung)

**Hinweis:** Die Backend-Architektur, die Graph-Engine und die API-Endpunkte sind vollständig funktionsfähig und getestet. Die grafische Benutzeroberfläche (Web UI) befindet sich aktuell noch in der Entwicklung. In Kürze wird das System um ein responsives Frontend erweitert, welches auf **Tailwind CSS** basiert und die berechneten Daten über **Mermaid.js** visuell als interaktive Graphen darstellt.

---
algorithmus
## <a id="projektstruktur"></a>📂 Projektstruktur

Um die Komplexität niedrig zu halten, wurde die Architektur als logische Schichtentrennung (Namespaces/Ordner) innerhalb eines einzigen API-Projekts realisiert. Die Schichten greifen strikt von außen nach innen zu:

```
DreiF.ImpactAnalyzer/
│
├── 📁 DreiF.ImpactAnalyzer.Api          # Hauptprojekt (Web API)
│   ├── 📁 Application                   # Core-Logik: DTOs, Services, Interfaces, Validators
│   ├── 📁 Controllers                   # REST-API Endpunkte
│   ├── 📁 Domain                        # Kern-Entitäten, Enums & Result Pattern
│   ├── 📁 Infrastructure                # DbContext, Repositories, UoW
│   └── 📁 Migrations                    # EF Core Datenbank-Migrationen
│
└── 📁 DreiF.ImpactAnalyzer.Tests        # Unabhängiges Test-Projekt
    └── 📁 ServiceTests                  # xUnit & Moq basierte Unit-Tests
```

---

## <a id="algorithmus"></a>🧠 Kern-Algorithmus & Logik

Das System analysiert Abhängigkeiten effizient durch drei optimierte Mechanismen:

- **Iteratives DFS (Expliziter Stack):** Nutzt einen `Stack<T>` anstelle von Rekursion. Dies verhindert eine `StackOverflowException` selbst bei zehntausenden Software-Assets.

- **Zykluserkennung (Cycle Detection):** Erkennt Endlosschleifen über Zustands-Sets (`inProzess`, `inFinished`) und bricht den Durchlauf sicher ab (`HasCircularDependency = true`).

- **Blast-Radius-Analyse:** Durchläuft den Graphen gezielt (Upstream/Downstream) und berechnet geschäftskritische Metriken wie `TotalUsersAtRisk` und `ImpactSystemCount`.

- **Mermaid.js-Export:** Konvertiert das Ergebnis direkt in valides Markup für die grafische Darstellung im Frontend.


---

## <a id="systemarchitektur"></a>📐 Systemarchitektur & Ablauf

Die Systemarchitektur des `DreiF.ImpactAnalyzer` ist darauf ausgelegt, komplexe Graphen-Operationen effizient und wartbar zu verarbeiten. Dabei stehen zwei wesentliche Entwurfsentscheidungen im Fokus:

1. **Backend-Heavy / Thin-Client Ansatz:** Die gesamte rechenintensive Geschäftslogik – von der iterativen DFS-Analyse bis hin zur Generierung des fertigen Mermaid-Codes – ist vollständig in der Application-Layer gekapselt. Das Frontend bleibt dadurch sehr leichtgewichtig.

2. **Fail-Fast & Result Pattern:** Um Systemressourcen zu schonen, setzt die Architektur auf eine zentralisierte Fehlerbehandlung. Ungültige Anfragen werden frühzeitig an der API-Grenze abgefangen, bevor die aufwendige Graphen-Engine gestartet wird.


Das folgende Sequenzdiagramm veranschaulicht diesen optimierten Datenfluss am Beispiel der Impact-Analyse:

```mermaid
sequenceDiagram
    autonumber
    actor UI as Web Client (Tailwind)

    box rgb(240, 248, 255) API-Schicht
        participant Ctrl as AnalysisController
        participant Base as ApiController
    end

    box rgb(255, 240, 245) Application-Schicht (Core)
        participant App as ImpactAnalysisService
        participant Engine as DFS & Mermaid Engine
    end

    box rgb(240, 255, 240) Infrastruktur-Schicht
        participant Repo as Repository / DB
    end

    UI->>Ctrl: GET /api/impact/{id}?direction=...
    Ctrl->>App: ImpactAnalysisAsync()

%% Abfrage von Daten und Fehlerbehandlung
    App->>Repo: Root-Asset & Graph-Abhängigkeiten abfragen
    Repo-->>App: Daten (Entitäten)

    alt ❌ [Daten-/Validierungsfehler: Ungültige ID, Nicht gefunden, Kein Graph]
        App-->>Base: Result.Failure(Error)
        note over Base: Zentrale Fehlerbehandlung
        Base-->>Ctrl: HTTP-Status mappen (400, 404, 503)
        Ctrl-->>UI: Entsprechender HTTP-Fehler

    else ✅ [Gültige Daten: Start der Core-Logik]
        App->>Engine: Iteratives DFS & Risikobewertung starten
        note over Engine: Graph-Traversierung (Upstream/Downstream)<br/>Berechnung des Blast Radius
        Engine-->>App: Berichtsdaten (Knoten, Gesamtbenutzer...)

        App->>Engine: GenerateGraph(ReportData)
        Engine-->>App: Mermaid-Markup-String

        App-->>Base: Result.Success(ReportDto)
        Base-->>Ctrl: HTTP 200 OK
        Ctrl-->>UI: JSON-Ergebnis (Inklusive Diagramm-Code)

        note over UI: Web-Client rendert den String<br/>direkt als interaktiven Graphen!
    end
```

---

## <a id="tech-stack"></a>🛠️ Tech Stack

- **Core & Architektur:** .NET 8.0 (ASP.NET Core Web API) | Clean Architecture Prinzipien

- **Datenbank & ORM:** Entity Framework Core | SQL Server (LocalDB)

- **Frontend (Geplant):** MVC | Tailwind CSS | Mermaid.js

- **Testing:** xUnit | FluentAssertions | Moq

- **IDE:** JetBrains Rider


---

## <a id="startanleitung"></a>⚙️ Startanleitung (Quick Start)

### ⚡ Setup & Start

Führen Sie folgende Befehle nacheinander im Root-Verzeichnis (dort, wo die `.sln`-Datei liegt) aus:

```
# 1. Datenbank-Migrationen anwenden
dotnet ef database update --project DreiF.ImpactAnalyzer.Api

# 2. Web API starten
dotnet run --project DreiF.ImpactAnalyzer.Api
```

_Die API ist anschließend unter `http://localhost:5165` (oder dem in den Properties definierten Port) erreichbar._

### 🔒 Datenbank-Konfiguration (Optional)

Standardmäßig wird die lokale Windows-LocalDB verwendet. Für macOS/Linux oder eigene Instanzen kann die Verbindung über den Secret Manager sicher angepasst werden, ohne die `appsettings.json` zu verändern:

```
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Ihre-Verbindungszeichenfolge" --project DreiF.ImpactAnalyzer.Api
```

---

## <a id="apidokumentation"></a>🌐 API-Dokumentation & Testbarkeit

Das System legt großen Wert auf eine einfache Integration und kontinuierliche Testbarkeit (Testability). Hierfür wurde folgender Mechanismus implementiert:

*   **Automatische OpenAPI (Swagger UI):** Durch die nahtlose Integration von XML-Kommentaren direkt über den Controller-Schnittstellen wird die API-Spezifikation vollautomatisch generiert. Nach dem Start des API-Projekts ist die interaktive Dokumentation direkt im Browser aufrufbar:
    > 🔗 **Swagger UI:** `http://localhost:5165/swagger` (Bietet die Möglichkeit, alle Endpunkte direkt über "Try it out" mit vordefinierten Testdaten zu prüfen).

### 🧪 Qualitätssicherung (Testing)

Um die Zuverlässigkeit der Impact-Analyse-Engine (z.B. Erkennung von zirkulären Abhängigkeiten und Diamond-Paths) zu gewährleisten, verfügt das Projekt über eine umfassende xUnit-Testsuite.

Führen Sie alle Unit-Tests mit folgendem Befehl im Root-Verzeichnis aus:

```
dotnet test
```