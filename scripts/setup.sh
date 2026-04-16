#!/usr/bin/env bash
# First-time dev setup for HuMotivatoren.
# Idempotent — safe to re-run.

set -euo pipefail

cd "$(dirname "$0")/.."

bold() { printf '\033[1m%s\033[0m\n' "$*"; }
ok()   { printf '  \033[32m✓\033[0m %s\n' "$*"; }
warn() { printf '  \033[33m!\033[0m %s\n' "$*"; }
fail() { printf '  \033[31m✗\033[0m %s\n' "$*"; exit 1; }

bold "Checking prerequisites"
command -v dotnet >/dev/null || fail ".NET SDK not found. Install .NET 10 SDK: https://dotnet.microsoft.com/download"
ok "dotnet: $(dotnet --version)"

# node may be provided by nvm/fnm (shell functions, not on PATH in non-interactive shells).
if ! command -v node >/dev/null 2>&1; then
  if [ -s "${NVM_DIR:-$HOME/.nvm}/nvm.sh" ]; then
    # shellcheck disable=SC1091
    . "${NVM_DIR:-$HOME/.nvm}/nvm.sh"
  elif command -v fnm >/dev/null 2>&1; then
    eval "$(fnm env)"
  fi
fi
command -v node >/dev/null || fail "Node.js not found. Install Node 22+: https://nodejs.org"
node_major=$(node --version | sed 's/v//' | cut -d. -f1)
if [ "$node_major" -lt 22 ]; then
  warn "Node $(node --version) detected — we recommend Node 22+"
else
  ok "node: $(node --version)"
fi

command -v npm >/dev/null || fail "npm not found (should ship with Node)"
ok "npm: $(npm --version)"

if command -v docker >/dev/null 2>&1; then
  ok "docker: $(docker --version | awk '{print $3}' | tr -d ,)"
else
  warn "docker not found — optional, but 'docker compose up' is the easiest run path"
fi

bold "Installing git hooks"
if [ -d .git ]; then
  git config core.hooksPath .githooks
  chmod +x .githooks/pre-push
  ok "hooks path set to .githooks (blocks direct push to main)"
else
  warn "Not a git repo — skipping hooks. Run 'git init' or clone from GitHub first."
fi

bold "Restoring .NET packages"
dotnet restore HuMotivatoren.slnx
ok "dotnet restore complete"

bold "Installing frontend dependencies"
(cd src/HuMotivatoren.Web && npm install)
ok "npm install complete"

bold "Setup complete"
cat <<'EOF'

Next steps — pick one:

  Docker (single command, matches prod):
    docker compose up --build
    open http://localhost:8080

  Two terminals (fast dev loop):
    Terminal 1:  dotnet run --project src/HuMotivatoren.Api
    Terminal 2:  cd src/HuMotivatoren.Web && npm run dev
    open http://localhost:5173

Run tests:
    dotnet test HuMotivatoren.slnx
    cd src/HuMotivatoren.Web && npm test

EOF
