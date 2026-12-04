#!/usr/bin/env bash
set -euo pipefail

dotnet_install_dir="$HOME/.dotnet"

if [[ "$(uname -s)" != "Linux" ]]; then
    printf 'The local .NET SDK setup is available on Linux only.\n' >&2
    exit 1
fi

dotnet_command="$(command -v dotnet || true)"
if [[ -z "$dotnet_command" && -n "${DOTNET_ROOT:-}" && -x "$DOTNET_ROOT/dotnet" ]]; then
    dotnet_command="$DOTNET_ROOT/dotnet"
fi
if [[ -z "$dotnet_command" && -x "$dotnet_install_dir/dotnet" ]]; then
    dotnet_command="$dotnet_install_dir/dotnet"
fi

if [[ -n "$dotnet_command" ]] && "$dotnet_command" --list-sdks | awk '$1 ~ /^10\./ { found = 1 } END { exit !found }'; then
    printf '.NET 10 SDK is already available through %s\n' "$dotnet_command"
    exit 0
fi

printf '%s\n' 'Step 1/2: Download the official .NET installer to a temporary directory.'
temporary_dir="$(mktemp -d "${TMPDIR:-/tmp}/sidekick-dotnet-install.XXXXXX")"
trap 'rm -rf -- "$temporary_dir"' EXIT
curl --fail --location --silent --show-error --retry 3 \
    https://dot.net/v1/dotnet-install.sh \
    --output "$temporary_dir/dotnet-install.sh"

printf '%s\n' 'Step 2/2: Install the latest .NET 10 SDK under ~/.dotnet (no system package changes).'
bash "$temporary_dir/dotnet-install.sh" --channel 10.0 --install-dir "$dotnet_install_dir" --no-path

if ! "$dotnet_install_dir/dotnet" --list-sdks | awk '$1 ~ /^10\./ { found = 1 } END { exit !found }'; then
    printf 'The .NET installer finished without a .NET 10 SDK in %s.\n' "$dotnet_install_dir" >&2
    exit 1
fi

printf '.NET SDK installed at %s/dotnet\n' "$dotnet_install_dir"
printf 'The AppImage runner discovers this installation automatically.\n'