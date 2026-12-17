# Flashcards

Karteikarten-Webanwendung mit ASP.NET Core und .NET 10. Karten liegen in thematischen **Boxen** (z. B. „Netzwerktechnik“) und werden nach einer festen Intervallregel wiederholt.

> **Status:** in Entwicklung (MVP). Domain, Datenbank, REST-API (inkl. OpenAPI) und die MVC-Weboberfläche für Boxen, Karten und Lernmodus stehen. Bis zur Anmeldung arbeiten API und Web mit einer festen Entwicklungs-`UserId`, die nur in der Umgebung `Development` gilt. Als Nächstes folgt die Anmeldung über Keycloak, danach Integrationstests.

## Funktionen (MVP)

- Registrierung und Login über Keycloak (OpenID Connect, JWT mit RS256) *(geplant)*
- Boxen anlegen, umbenennen und löschen
- Karten mit Vorder- und Rückseite verwalten
- Lernmodus: fällige Karten abfragen, Antwort aufdecken, „gewusst / nicht gewusst“ markieren
- Jeder Nutzer sieht und ändert nur seine eigenen Daten

## Wiederholungsregel

Intervalle in Tagen: **1 → 3 → 5 → 7 → 14 → 21**

- Richtig beantwortet: eine Stufe weiter, nächste Fälligkeit = heute + Intervall
- Falsch beantwortet: zurück auf Anfang, Karte kommt in derselben Sitzung erneut
- Der Tag wird serverseitig in `Europe/Berlin` bestimmt

## Architektur

Die Solution folgt einer Schichtenarchitektur. Fachlogik, Datenzugriff und Oberfläche sind getrennt. Die Anmeldung übernimmt Keycloak als externer Identity-Provider, der lokal in einem Docker-Container läuft und kein eigenes Projekt in der Solution ist.

### Überblick

```
                     ┌──────────────────┐
  Login ───────────► │ Keycloak         │  Identity-Provider (Docker),
                     │ Realm flashcards │  Realm-Export im Repo
                     └────────┬─────────┘
                              │ OIDC, JWT (RS256)
                              ▼
┌──────────┐  HTTP   ┌──────────────────┐  Bearer-Token  ┌──────────────────┐
│ Browser  │ ──────► │ Flashcards.Web   │ ─────────────► │ Flashcards.Api   │
└──────────┘         │ MVC, Tokens im   │                │ REST, prüft Token│
                     │ HttpOnly-Cookie  │                │ und Ownership    │
                     └──────────────────┘                └───┬──────────┬───┘
                                                             │          │ nur DI-
                                                             ▼          ▼ Registrierung
                                           ┌──────────────────┐   ┌──────────────────┐
                                           │ Application      │ ◄─│ Infrastructure   │
                                           │ Use Cases,       │   │ EF Core, Repos,  │
                                           │ Interfaces       │   │ Migrationen      │
                                           └────────┬─────────┘   └────────┬─────────┘
                                                    ▼                     ▼
                                           ┌──────────────────┐   ┌──────────────────┐
                                           │ Domain           │   │ SQL Server       │
                                           │ Entitäten, Regeln│   │ (LocalDB)        │
                                           └──────────────────┘   └──────────────────┘
```

### Projekte

| Projekt | Aufgabe |
|---|---|
| `Flashcards.Web` | Weboberfläche (ASP.NET Core MVC: Controller, Views, ViewModels). Spricht nur per typisiertem `HttpClient` mit der API. Meldet Nutzer per OpenID Connect bei Keycloak an *(geplant)* |
| `Flashcards.Api` | REST-API für Boxen, Karten und Lernmodus. Validiert das Token, prüft die Ownership und ist Composition Root (hier werden alle Teile per Dependency Injection zusammengesteckt) |
| `Flashcards.Application` | Use Cases / Services, Repository-Interfaces und `Result`-Typen für erwartbare Fehler |
| `Flashcards.Domain` | Entitäten (`Box`, `Card`) und Geschäftsregeln wie die Wiederholungslogik |
| `Flashcards.Infrastructure` | `FlashcardsDbContext`, Fluent-API-Konfiguration, Migrationen, Repository-Implementierungen |
| `Flashcards.Contracts` | DTOs für Requests und Responses zwischen Web und API |
| `*.Tests` | Unit-Tests (Domain, Application, Api, Web) und Integrationstests (API), jeweils xUnit |
| Keycloak | kein Projekt, sondern Docker-Container: Registrierung, Login, Passwörter und Signaturschlüssel |

### Abhängigkeiten

```
Api            → Application → Domain
Infrastructure → Application → Domain
Api            → Infrastructure   (nur für die Registrierung in Program.cs)
Web            → Contracts
```

- Die Domain kennt weder EF Core noch ASP.NET Core.
- Die Controller der API arbeiten nur gegen Application, nie direkt gegen Infrastructure.
- Repository-Interfaces liegen in Application, die Implementierungen sind `internal` in Infrastructure.
- Die Weboberfläche greift nie direkt auf die Datenbank zu und kennt keine Entitäten.

### Authentifizierung und Autorisierung

| | Zuständig | Umsetzung |
|---|---|---|
| **Authentifizierung** („Wer bist du?“) | Keycloak | prüft Benutzername und Passwort, stellt ein signiertes JWT aus |
| **Autorisierung** („Was darfst du?“) | `Flashcards.Api` / Application | liest die `UserId` (`sub`-Claim) aus dem Token und prüft bei jeder Operation, ob die Box bzw. Karte diesem Nutzer gehört |

Keycloak signiert mit seinem privaten Schlüssel. Die API lädt den öffentlichen Schlüssel automatisch über die OIDC-Metadaten (JWKS-Endpunkt), prüft Signatur, Issuer, Audience und Ablaufzeit und kann selbst keine Tokens ausstellen. Die Web-App meldet per Authorization Code Flow mit PKCE an, hält die Tokens verschlüsselt in einem HttpOnly-Cookie (für JavaScript nicht lesbar) und reicht das Access Token als `Authorization: Bearer` an die API weiter. Formulare sind per Antiforgery gegen CSRF geschützt.

Bis Keycloak angebunden ist, liefert genau eine Stelle in der API (`ICurrentUser`) eine feste `UserId` aus `appsettings.Development.json`. Außerhalb von `Development` startet die API damit nicht. Mit Keycloak wird nur diese Stelle auf den `sub`-Claim umgestellt, Services und Controller bleiben unverändert.

### Drei Arten von Modellen

| Art | Ort | Zweck |
|---|---|---|
| Entität | `Flashcards.Domain` | Fachdaten und Regeln, wird gespeichert |
| DTO | `Flashcards.Contracts` | Datenform zwischen Web und API |
| ViewModel | `Flashcards.Web` | Datenform für genau eine Seite |

### Ordnerstruktur

```
Flashcards/
├── Flashcards.Api/
│   ├── Controllers/         BoxesController, CardController, StudyController
│   ├── CurrentDate/         „heute“ in Europe/Berlin
│   ├── CurrentUser/         zentrale Quelle der UserId
│   └── ErrorHandling/       einheitliche Fehlerantworten (ProblemDetails)
├── Flashcards.Web/
│   ├── ApiClients/          typisierte HttpClients für die API
│   ├── Controllers/         Boxes, Cards, Learn, Home
│   ├── ViewModels/
│   └── Views/
├── Flashcards.Application/
│   ├── Abstractions/        IBaseRepository, IBoxRepository, ICardRepository
│   ├── Common/              Result, Result<T>, ResultError
│   └── Services/            BoxService, CardService, StudyService
├── Flashcards.Domain/
│   └── Model/               BaseModel, Box, Card
├── Flashcards.Infrastructure/
│   ├── Database/            FlashcardsDbContext, DependencyInjection
│   ├── Migrations/
│   └── Repositories/        BoxRepository, CardRepository
├── Flashcards.Contracts/
│   └── ModelDtos/
├── Flashcards.Domain.Tests/
├── Flashcards.Application.Tests/
├── Flashcards.Api.Tests/
├── Flashcards.Api.IntegrationTests/
├── Flashcards.Web.Tests/
└── docs/                    Architekturmodell (Visual Paradigm)
```

## Tech-Stack

.NET 10 · ASP.NET Core MVC & Web API · EF Core · SQL Server (LocalDB) · Keycloak (Docker) · OpenID Connect · JWT (RS256) · OpenAPI mit Scalar · xUnit

## Lokal starten

Voraussetzungen: .NET 10 SDK, SQL Server LocalDB, `dotnet-ef` (als lokales Tool, `dotnet tool restore`). Für die Anmeldung kommt später Docker dazu.

```bash
git clone https://github.com/Eckerslab/Flashcards.git
cd Flashcards
dotnet tool restore
dotnet ef database update --project Flashcards.Infrastructure --startup-project Flashcards.Api
dotnet run --project Flashcards.Api --launch-profile https
dotnet run --project Flashcards.Web --launch-profile https
```

- Die API läuft unter `https://localhost:7239`, die OpenAPI-Dokumentation (Scalar) unter `https://localhost:7239/scalar/v1`.
- Die Weboberfläche läuft unter `https://localhost:7268` und spricht die API über `FlashcardsApi:BaseAddress` in `appsettings.json` an.

## Warum Keycloak statt eigenem Auth-Dienst

Ursprünglich war ein selbst gebauter Auth-Dienst mit ASP.NET Core Identity geplant. Ich habe mich dagegen entschieden, weil Passwort-Hashing, Schlüsselverwaltung und Token-Ausstellung sicherheitskritischer Code sind, den man in der Praxis nicht selbst schreibt. Keycloak ist ein etablierter Open-Source-Identity-Provider, läuft lokal per Docker ohne Cloud-Konto und wird über einen Realm-Export im Repo reproduzierbar konfiguriert. So bleibt der Fokus des Projekts auf der sauberen Trennung von Authentifizierung (Keycloak) und Autorisierung (Ownership-Prüfung in der API).
