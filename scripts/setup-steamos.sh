#!/usr/bin/env bash
set -euo pipefail

script_dir="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"

if [[ "$(uname -s)" != "Linux" ]]; then
    printf 'This setup script supports SteamOS/Linux only.\n' >&2
    exit 1
fi

if [[ -r /etc/os-release ]]; then
    . /etc/os-release
fi
if [[ "${ID:-}" != "steamos" && " ${ID_LIKE:-} " != *" steamos "* ]]; then
    printf 'SteamOS was not detected. For supported Debian/Ubuntu, Fedora, or Arch systems, run: ./scripts/setup-linux.sh\n' >&2
    exit 1
fi

if (( EUID == 0 )); then
    printf 'Run this script as your regular SteamOS user, not as root.\n' >&2
    exit 1
fi

printf '%s\n' 'Step 1/5: Check the tools needed to install Homebrew.'
for required_command in curl git bash xz sha256sum tar awk; do
    if ! command -v "$required_command" >/dev/null 2>&1; then
        printf 'Required command is missing: %s. Install it using SteamOS guidance, then rerun this script.\n' "$required_command" >&2
        exit 1
    fi
done

brew_path="$(command -v brew || true)"
if [[ -z "$brew_path" && -x /home/linuxbrew/.linuxbrew/bin/brew ]]; then
    brew_path=/home/linuxbrew/.linuxbrew/bin/brew
fi

printf '%s\n' 'Step 2/5: Check Homebrew and install it with the official Linux installer if needed.'
if [[ -z "$brew_path" ]]; then
    /bin/bash -c "$(curl --fail --location --silent --show-error https://raw.githubusercontent.com/Homebrew/install/HEAD/install.sh)"
    if [[ -x /home/linuxbrew/.linuxbrew/bin/brew ]]; then
        brew_path=/home/linuxbrew/.linuxbrew/bin/brew
    else
        brew_path="$(command -v brew || true)"
    fi
fi

if [[ -z "$brew_path" || ! -x "$brew_path" ]]; then
    printf 'Homebrew was not found after installation. Review the installer output and rerun this script.\n' >&2
    exit 1
fi
printf 'Homebrew is available at %s\n' "$brew_path"

brew_prefix="$("$brew_path" --prefix)"
printf -v brew_shellenv_line 'eval "$(%q shellenv bash)"' "$brew_path"
if [[ -f "$HOME/.bashrc" ]] && ! grep -Fqx -- "$brew_shellenv_line" "$HOME/.bashrc"; then
    printf '\n%s\n' "$brew_shellenv_line" >> "$HOME/.bashrc"
elif [[ ! -f "$HOME/.bashrc" ]]; then
    printf '%s\n' "$brew_shellenv_line" > "$HOME/.bashrc"
fi
eval "$("$brew_path" shellenv bash)"

printf '%s\n' 'Step 3/5: Install the Docker CLI, Compose plugin, and Colima container engine.'
"$brew_path" install docker docker-compose colima

docker_config_dir="${DOCKER_CONFIG:-$HOME/.docker}"
compose_plugin="$brew_prefix/lib/docker/cli-plugins/docker-compose"
compose_link="$docker_config_dir/cli-plugins/docker-compose"
if [[ ! -x "$compose_plugin" && -x "$brew_prefix/bin/docker-compose" ]]; then
    compose_plugin="$brew_prefix/bin/docker-compose"
fi
if [[ -x "$compose_plugin" ]]; then
    mkdir -p "$(dirname -- "$compose_link")"
    if [[ -L "$compose_link" ]] && [[ "$(readlink -f -- "$compose_link")" == "$(readlink -f -- "$compose_plugin")" ]]; then
        :
    elif [[ -e "$compose_link" || -L "$compose_link" ]]; then
        printf 'Compose plugin path already exists and was left unchanged: %s\n' "$compose_link" >&2
    else
        ln -s "$compose_plugin" "$compose_link"
    fi
fi

if ! docker compose version >/dev/null 2>&1; then
    printf 'Docker Compose was installed but is not discoverable as a Docker CLI plugin. Check %s.\n' "$compose_link" >&2
    exit 1
fi

printf '%s\n' 'Step 4/5: Start Colima and verify that the Docker engine is ready.'
colima start
if ! docker info >/dev/null; then
    printf 'Colima started but Docker could not connect. Review the output above, then rerun this script.\n' >&2
    exit 1
fi

printf '%s\n' 'Step 5/5: Install the .NET 10 SDK and pinned Node.js runtime under user-writable storage when needed.'
bash "$script_dir/setup-dotnet-linux.sh"
bash "$script_dir/setup-node-linux.sh"

printf '%s\n' 'SteamOS setup is complete. Homebrew, Colima, the .NET SDK, and the pinned Node runtime are ready.'
printf '%s\n' 'Build and launch the AppImage with: ./scripts/run-appimage.sh'