#!/usr/bin/env bash
#
# grim-damage development environment installer
# Target: Linux Mint 22.3 / Ubuntu 24.04 base
#
# Installs:
#   - Git and development utilities
#   - Linux desktop development libraries
#   - .NET 10 LTS SDK (user-local)
#   - Avalonia project templates
#
# Safe to run multiple times.

set -Eeuo pipefail

SCRIPT_NAME="$(basename "$0")"
DOTNET_DIR="${HOME}/.dotnet"
DOTNET_CHANNEL="10.0"

RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m'

info() {
    echo -e "${BLUE}[INFO]${NC} $*"
}

success() {
    echo -e "${GREEN}[OK]${NC} $*"
}

warn() {
    echo -e "${YELLOW}[WARN]${NC} $*"
}

error() {
    echo -e "${RED}[ERROR]${NC} $*" >&2
}

fail() {
    error "$*"
    exit 1
}

# --------------------------------------------------
# Verify operating system
# --------------------------------------------------

if [[ ! -f /etc/os-release ]]; then
    fail "Cannot identify Linux distribution."
fi

source /etc/os-release

if [[ "${ID:-}" != "linuxmint" &&
      "${ID:-}" != "ubuntu" ]]; then
    fail "Unsupported distribution: ${ID:-unknown}"
fi

if [[ "$(uname -m)" != "x86_64" &&
      "$(uname -m)" != "aarch64" ]]; then
    fail "Unsupported architecture: $(uname -m)"
fi

info "Distribution: ${PRETTY_NAME:-unknown}"
info "Architecture: $(uname -m)"

# --------------------------------------------------
# Verify we're not running as root
# --------------------------------------------------

if [[ "$EUID" -eq 0 ]]; then
    fail "Do not run this script with sudo. It will request sudo when needed."
fi

# --------------------------------------------------
# Check required commands
# --------------------------------------------------

for cmd in sudo apt-get curl; do
    command -v "$cmd" >/dev/null 2>&1 ||
        fail "Required command not found: $cmd"
done

# --------------------------------------------------
# Install APT dependencies
# --------------------------------------------------

info "Updating APT package lists..."

sudo apt-get update

PACKAGES=(
    git
    curl
    ca-certificates
    unzip
    zip
    build-essential
    pkg-config

    # Avalonia / Linux desktop native dependencies
    libfontconfig1
    libfreetype6
    libx11-6
    libx11-xcb1
    libice6
    libsm6
    libxrender1
    libxcb1
    libxcb-shape0
    libxcb-randr0
    libxcb-xfixes0
    libxcb-render0
    libxcb-shm0
    libxkbcommon0
    libxkbcommon-x11-0
    libwayland-client0
)

info "Installing system dependencies..."

sudo apt-get install -y "${PACKAGES[@]}"

success "System dependencies installed."

# --------------------------------------------------
# Install .NET SDK locally
# --------------------------------------------------

mkdir -p "$DOTNET_DIR"

info "Installing .NET ${DOTNET_CHANNEL} SDK into ${DOTNET_DIR}..."

INSTALL_SCRIPT="$(mktemp)"

trap 'rm -f "$INSTALL_SCRIPT"' EXIT

curl -fsSL \
    https://dot.net/v1/dotnet-install.sh \
    -o "$INSTALL_SCRIPT"

bash "$INSTALL_SCRIPT" \
    --channel "$DOTNET_CHANNEL" \
    --install-dir "$DOTNET_DIR" \
    --no-path

success ".NET SDK installation completed."

# --------------------------------------------------
# Configure PATH
# --------------------------------------------------

BASHRC="${HOME}/.bashrc"

PATH_BLOCK='# grim-damage development environment
export DOTNET_ROOT="$HOME/.dotnet"
export PATH="$DOTNET_ROOT:$DOTNET_ROOT/tools:$PATH"'

if ! grep -qF '# grim-damage development environment' "$BASHRC" 2>/dev/null; then
    {
        echo
        echo "$PATH_BLOCK"
    } >> "$BASHRC"

    info "Added .NET environment to ~/.bashrc"
else
    info ".NET environment already configured in ~/.bashrc"
fi

export DOTNET_ROOT="$DOTNET_DIR"
export PATH="$DOTNET_DIR:$DOTNET_DIR/tools:$PATH"

# --------------------------------------------------
# Verify .NET
# --------------------------------------------------

if ! command -v dotnet >/dev/null 2>&1; then
    fail ".NET command is not available."
fi

SDK_VERSION="$(dotnet --version)"

success "Installed .NET SDK: ${SDK_VERSION}"

echo
info "Installed SDKs:"
dotnet --list-sdks

echo
info "Installed runtimes:"
dotnet --list-runtimes

# --------------------------------------------------
# Install Avalonia templates
# --------------------------------------------------

info "Installing Avalonia project templates..."

dotnet new install Avalonia.Templates

success "Avalonia templates installed."

# --------------------------------------------------
# Verify Git
# --------------------------------------------------

echo
info "Git version:"
git --version

# --------------------------------------------------
# Completion
# --------------------------------------------------

echo
echo "=============================================="
success "grim-damage development environment ready!"
echo "=============================================="
echo
echo "Development environment:"
echo "  .NET SDK:       ${SDK_VERSION}"
echo "  .NET directory: ${DOTNET_DIR}"
echo "  Project:        ~/Code/grim-damage"
echo
echo "Next steps:"
echo
echo "  1. Open a new terminal."
echo "  2. cd ~/Code/grim-damage"
echo "  3. dotnet --info"
echo "  4. dotnet new list avalonia"
echo
echo "No original project files have been modified."
echo
