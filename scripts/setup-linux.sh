#!/usr/bin/env bash
set -euo pipefail

script_dir="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"

if [[ "$(uname -s)" != "Linux" ]]; then
    printf 'This setup script supports Linux distributions only.\n' >&2
    exit 1
fi

if [[ -r /etc/os-release ]]; then
    . /etc/os-release
fi

os_id="${ID:-unknown}"
os_like="${ID_LIKE:-}"
if [[ "$os_id" == "steamos" || " $os_like " == *" steamos "* ]]; then
    printf 'SteamOS detected. Run: ./scripts/setup-steamos.sh\n' >&2
    exit 1
fi

if (( EUID == 0 )); then
    printf 'Run this script as your regular user so the SDK and Node are installed in your account.\n' >&2
    exit 1
fi

case "$os_id $os_like" in
    *debian*|*ubuntu*|*linuxmint*|*pop*) package_manager="apt" ;;
    *fedora*|*rhel*|*centos*|*rocky*|*alma*) package_manager="dnf" ;;
    *arch*|*manjaro*|*endeavour*) package_manager="pacman" ;;
    *)
        printf 'Unsupported Linux distribution: %s (ID_LIKE=%s). Supported families are Debian/Ubuntu, Fedora/RHEL, and Arch.\n' \
            "$os_id" "$os_like" >&2
        exit 1
        ;;
esac

need_packages=false
for required_command in curl xz sha256sum tar awk; do
    if ! command -v "$required_command" >/dev/null 2>&1; then
        need_packages=true
    fi
done

container_engine_ready=false
if command -v docker >/dev/null 2>&1 && docker info >/dev/null 2>&1; then
    container_engine_ready=true
elif command -v podman >/dev/null 2>&1 && podman info >/dev/null 2>&1; then
    container_engine_ready=true
fi
if [[ "$container_engine_ready" == false ]]; then
    need_packages=true
fi

if [[ "$need_packages" == true ]]; then
    if ! command -v sudo >/dev/null 2>&1; then
        printf 'The missing system packages require sudo. Install them with your administrator, then rerun this script.\n' >&2
        exit 1
    fi

    printf '%s\n' 'Step 1/4: Install missing download/archive tools and a container engine with the distro package manager.'
    case "$package_manager" in
        apt)
            system_packages=(ca-certificates curl coreutils gawk tar xz-utils)
            [[ "$container_engine_ready" == true ]] || system_packages+=(podman)
            printf '%s' 'Commands: sudo apt-get update && sudo apt-get install --yes'
            printf ' %s' "${system_packages[@]}"
            printf '\n'
            sudo apt-get update
            sudo apt-get install --yes "${system_packages[@]}"
            ;;
        dnf)
            system_packages=(ca-certificates curl coreutils gawk tar xz)
            [[ "$container_engine_ready" == true ]] || system_packages+=(podman)
            printf '%s' 'Command: sudo dnf install --yes'
            printf ' %s' "${system_packages[@]}"
            printf '\n'
            sudo dnf install --yes "${system_packages[@]}"
            ;;
        pacman)
            system_packages=(ca-certificates curl coreutils gawk tar xz)
            [[ "$container_engine_ready" == true ]] || system_packages+=(podman)
            printf '%s' 'Command: sudo pacman -S --needed'
            printf ' %s' "${system_packages[@]}"
            printf '\n'
            sudo pacman -S --needed --noconfirm "${system_packages[@]}"
            ;;
    esac
else
    printf '%s\n' 'Step 1/4: Required system tools and a container engine are already available.'
fi

printf '%s\n' 'Step 2/4: Verify a usable container engine.'
if command -v podman >/dev/null 2>&1 && podman info >/dev/null; then
    printf '%s\n' 'Rootless Podman is ready.'
elif command -v docker >/dev/null 2>&1 && docker info >/dev/null; then
    printf '%s\n' 'Docker is ready.'
else
    printf 'No working Podman or Docker engine is available. Review the engine diagnostics above, then rerun this script.\n' >&2
    exit 1
fi

printf '%s\n' 'Step 3/4: Install the .NET 10 SDK under ~/.dotnet if it is not already available.'
bash "$script_dir/setup-dotnet-linux.sh"

printf '%s\n' 'Step 4/4: Install the pinned Node.js runtime under user-writable data storage if needed.'
bash "$script_dir/setup-node-linux.sh"

printf '%s\n' 'Linux setup is complete. Build and launch the AppImage with: ./scripts/run-appimage.sh'