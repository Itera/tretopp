# CLAUDE.md

This file provides guidance to Claude Code when working in this repository.

## Project

HuMotivatoren — hackathon project. Tells you (ir)relevant facts, stats,
visual/audio content, and (un)serious suggestions to spark motivation for
whatever you're about to do.

Repository: github.com/Itera/tretopp

## Tech Stack

| Layer | Choice | Notes |
|-------|--------|-------|
| Backend | .NET 10 (ASP.NET Core) | `HuMotivatoren.Api` — minimal API endpoints |
| Domain | .NET 10 class library | `HuMotivatoren.Core` — models, services |
| Frontend | Vue 3 + Vite + TypeScript | `HuMotivatoren.Web` — standalone SPA |
| CSS | Tailwind CSS v4 | Via `@tailwindcss/vite` plugin, no config file |
| Router | vue-router v4 | |
| Testing | xUnit (backend), Vitest (frontend) | `Tests.Unit` + `Tests.Integration` (WebApplicationFactory) |
| Container | Docker (multi-stage) | Single image serves API + built SPA |

## Project Structure

```
HuMotivatoren.slnx
src/
  HuMotivatoren.Api/              # Program.cs, endpoints, appsettings
  HuMotivatoren.Core/             # Models + services
  HuMotivatoren.Tests.Unit/       # Fast unit tests (no host)
  HuMotivatoren.Tests.Integration/# WebApplicationFactory-based API tests
  HuMotivatoren.Web/              # Vue 3 SPA
scripts/setup.sh
.githooks/pre-push
Dockerfile
docker-compose.yml
```

## API Conventions

- All endpoints under `/api/`
- Minimal API with route groups in `HuMotivatoren.Api/Endpoints/`

## Frontend Conventions

- Pages in `src/pages/` — one component per route
- Shared layout/shell in `src/components/`
- Tailwind CSS v4: utility classes in templates, no `@apply`, no config file
- Tests co-located in `src/tests/` using Vitest + happy-dom + @vue/test-utils

## Agents

Team-shared agents live in `.claude/agents/*.md` (this repo). Committed so
teammates can read, edit, and PR against them. Personal-only overrides
belong in `~/.claude/agents/` (user-level) — do not put them here.

## Commit Style

Imperative sentence, no scope prefix:
- `Add motivation endpoint stub`
- `Wire up Vue home page to /api/motivate`

## Task Tracking

tt project slug: `tretopp`

## Branch Policy

**Never push directly to main.** A pre-push hook in `.githooks/` enforces this.

- All changes go through branches and PRs
- Branch naming: `feature/`, `fix/`, `chore/`, etc.
