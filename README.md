# HuMotivatoren

Hackathon project — an inspiration/motivation sidekick. You tell it briefly
what you're about to do, and it responds with (ir)relevant facts, on-point
statistics, visual/audio content, and (un)serious suggestions — polished UI,
intelligent humor, configurable views.

## Assignment

> Når du trenger inspirasjon og arbeidslyst skal humotivatoren hjelpe deg.
> Du forteller kort hva du skal gjøre og den vil feks hente (i)relevant
> fakta, visuelle/audio innhold som bidrar til å skape et smil. Gjerne
> statistikk som er veldig treffende. Den skal anbefale (u)seriøse ting for
> å få inspirasjon.
>
> Den skal fremstå som et proft verktøy. Med intelligent humor og tips.
> Løsningen bør ha noen innstillinger og parametre. Kanskje noen ulike view
> som er tilpasset ulike personlighetstyper og innholdsvalg. Her har dere
> mange muligheter til å finne på (u)relevante ting.
>
> Vi skal holde oss til Iteras verdier. (Dvs at vi passer litt på hva AI
> finner på)
>
> **Løsning må**
> - benytte en LLM (info kommer på slack)
> - benytte en eller flere åpne APIer
> - ha frontend, backend og tester
> - kunne demonstreres visuelt på storskjerm (på 2 min)
>
> **Use cases:**
> - Jeg bør lese nyhetene og trenger inspirasjon
> - Ragulan vil jeg skal spille fotball, jeg trenger inspirasjon
> - Jeg er på hackathon med avdelingen og trenger inspirasjon
>
> En på laget setter opp en repo på github. Hjelp hverandre med å få det
> opp på alle PC'er. Alle på laget skal lage en PR, dvs prøve seg på
> minimum en prompt og få noe utviklet som deretter blir en del av
> løsningen.
>
> Målet er ikke perfeksjon, men å leke med AI, teste og få et presentabelt
> (u)profesjonelt resultat.

## Tech Stack

| Layer | Choice |
|-------|--------|
| Backend | .NET 10 (ASP.NET Core, minimal API) |
| Domain | .NET 10 class library |
| Frontend | Vue 3 + Vite + TypeScript |
| CSS | Tailwind CSS v4 |
| Testing | xUnit (backend), Vitest (frontend) |
| Container | Docker (multi-stage) |

## Prerequisites

- .NET 10 SDK
- Node.js 22+
- Docker (optional but recommended for running the full app)
- Git

## Local setup

HuMotivatoren talks to Azure OpenAI. Before running, copy the example env file
and fill in your Azure values:

```sh
cp .env.example .env
# edit .env: AZURE_OPENAI_ENDPOINT, AZURE_OPENAI_DEPLOYMENT, AZURE_OPENAI_API_KEY
```

Then in two terminals:

```sh
dotnet run --project src/HuMotivatoren.Api           # backend on :5099
cd src/HuMotivatoren.Web && npm run dev              # frontend on :5173
```

`.env` is gitignored; only `.env.example` is committed.

## Quick start (clone + run)

```sh
git clone https://github.com/Itera/tretopp.git
cd tretopp
./scripts/setup.sh
```

`setup.sh` installs git hooks, restores .NET packages, and installs
frontend deps. When it finishes, pick one of the **Run locally** options
below.

## Run locally

**Option A — Docker (one command, matches prod build):**

```sh
docker compose up --build
# open http://localhost:8080
```

**Option B — Two terminals (fast dev loop with hot reload):**

```sh
# Terminal 1 — backend
dotnet run --project src/HuMotivatoren.Api

# Terminal 2 — frontend (proxies /api to the backend)
cd src/HuMotivatoren.Web && npm run dev
# open http://localhost:5173
```

## Test

```sh
dotnet test HuMotivatoren.slnx                 # backend
cd src/HuMotivatoren.Web && npm test           # frontend
```

## Project layout

```
HuMotivatoren.slnx               # Solution file
src/
  HuMotivatoren.Api/             # ASP.NET Core host — minimal API endpoints
  HuMotivatoren.Core/            # Domain models + services
  HuMotivatoren.Tests.Unit/      # xUnit — service tests
  HuMotivatoren.Tests.Integration/ # xUnit — API tests (WebApplicationFactory)
  HuMotivatoren.Web/             # Vue 3 SPA
scripts/
  setup.sh                       # First-time dev setup
.githooks/pre-push               # Blocks direct push to main
Dockerfile                       # Multi-stage build (frontend + backend)
docker-compose.yml               # Local run target
```

## Workflow

- Branch from `main`: `feature/<short-name>`, `fix/<short-name>`, etc.
- Everyone on the team lands at least one PR.
- `main` is protected — the pre-push hook blocks direct pushes.
- Keep PRs small and demonstrable.
