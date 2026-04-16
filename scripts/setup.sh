#!/usr/bin/env bash
# First-time dev setup for HuMotivatoren.
# Idempotent — safe to re-run.

set -euo pipefail

readonly REQUIRED_DOTNET_MAJOR=10
readonly DOTNET_INSTALL_DIR="${DOTNET_INSTALL_DIR:-$HOME/.dotnet}"
readonly REQUIRED_NODE_MAJOR=22

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
readonly SCRIPT_DIR
cd "$SCRIPT_DIR/.."

bold() { printf '\033[1m%s\033[0m\n' "$*"; }
ok()   { printf '  \033[32m✓\033[0m %s\n' "$*"; }
warn() { printf '  \033[33m!\033[0m %s\n' "$*"; }
die()  { printf '  \033[31m✗\033[0m %s\n' "$*" >&2; exit "${2:-1}"; }

has_dotnet_major() {
  local major="$1"
  command -v dotnet >/dev/null 2>&1 || return 1
  dotnet --list-sdks 2>/dev/null | awk '{print $1}' | grep -q "^${major}\." || return 1
}

install_dotnet() {
  local major="$1"
  local install_script
  install_script="$(mktemp)"
  # shellcheck disable=SC2064
  trap "rm -f '$install_script'" EXIT

  bold "Installing .NET ${major} SDK into ${DOTNET_INSTALL_DIR} (user-local, no sudo)"
  curl -fsSL https://dot.net/v1/dotnet-install.sh -o "$install_script" \
    || die "Failed to download dotnet-install.sh. Install manually: https://dotnet.microsoft.com/download"

  bash "$install_script" --channel "${major}.0" --install-dir "$DOTNET_INSTALL_DIR" \
    || die "dotnet-install.sh failed. Install manually: https://dotnet.microsoft.com/download"

  rm -f "$install_script"
  trap - EXIT

  export DOTNET_ROOT="$DOTNET_INSTALL_DIR"
  export PATH="$DOTNET_INSTALL_DIR:$PATH"
}

ensure_dotnet() {
  if has_dotnet_major "$REQUIRED_DOTNET_MAJOR"; then
    ok "dotnet: $(dotnet --version) (.NET ${REQUIRED_DOTNET_MAJOR} SDK found)"
    return 0
  fi

  # Check if it's installed in the user-local dir from a previous run
  if [[ -x "$DOTNET_INSTALL_DIR/dotnet" ]]; then
    export DOTNET_ROOT="$DOTNET_INSTALL_DIR"
    export PATH="$DOTNET_INSTALL_DIR:$PATH"
    if has_dotnet_major "$REQUIRED_DOTNET_MAJOR"; then
      ok "dotnet: $(dotnet --version) (from $DOTNET_INSTALL_DIR)"
      warn "Add these to your shell profile (~/.bashrc or ~/.zshrc) so future terminals find it:"
      printf '      export DOTNET_ROOT="%s"\n' "$DOTNET_INSTALL_DIR"
      # shellcheck disable=SC2016  # '$PATH' must stay literal — it's rc-file text the user will paste
      printf '      export PATH="%s:$PATH"\n' "$DOTNET_INSTALL_DIR"
      return 0
    fi
  fi

  warn ".NET ${REQUIRED_DOTNET_MAJOR} SDK not found"
  install_dotnet "$REQUIRED_DOTNET_MAJOR"

  has_dotnet_major "$REQUIRED_DOTNET_MAJOR" \
    || die "Installed .NET, but dotnet still can't find a ${REQUIRED_DOTNET_MAJOR}.x SDK. Inspect $DOTNET_INSTALL_DIR."

  ok "dotnet: $(dotnet --version) (installed to $DOTNET_INSTALL_DIR)"
  warn "Add these to your shell profile (~/.bashrc or ~/.zshrc) so future terminals find it:"
  printf '      export DOTNET_ROOT="%s"\n' "$DOTNET_INSTALL_DIR"
  # shellcheck disable=SC2016  # '$PATH' must stay literal — it's rc-file text the user will paste
  printf '      export PATH="%s:$PATH"\n' "$DOTNET_INSTALL_DIR"
}

ensure_node() {
  # node may be provided by nvm/fnm (shell functions, not on PATH in non-interactive shells)
  if ! command -v node >/dev/null 2>&1; then
    if [[ -s "${NVM_DIR:-$HOME/.nvm}/nvm.sh" ]]; then
      # shellcheck disable=SC1091
      . "${NVM_DIR:-$HOME/.nvm}/nvm.sh"
    elif command -v fnm >/dev/null 2>&1; then
      eval "$(fnm env)"
    fi
  fi
  command -v node >/dev/null 2>&1 || die "Node.js not found. Install Node ${REQUIRED_NODE_MAJOR}+: https://nodejs.org"

  local node_major
  node_major="$(node --version | sed 's/v//' | cut -d. -f1)"
  if [[ "$node_major" -lt "$REQUIRED_NODE_MAJOR" ]]; then
    warn "Node $(node --version) detected — we recommend Node ${REQUIRED_NODE_MAJOR}+"
  else
    ok "node: $(node --version)"
  fi

  command -v npm >/dev/null 2>&1 || die "npm not found (should ship with Node)"
  ok "npm: $(npm --version)"
}

bold "Checking prerequisites"
ensure_dotnet
ensure_node

if command -v docker >/dev/null 2>&1; then
  ok "docker: $(docker --version | awk '{print $3}' | tr -d ,)"
else
  warn "docker not found — optional, but 'docker compose up' is the easiest run path"
fi

bold "Installing git hooks"
if [[ -d .git ]]; then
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
