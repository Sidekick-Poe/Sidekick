#!/usr/bin/env bash
set -euo pipefail

repo_root="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")/.." && pwd)"

if [[ "$(uname -s)" != "Linux" ]]; then
    printf 'The Velopack AppImage run profile is available on Linux only.\n' >&2
    exit 1
fi

cd "$repo_root"

dotnet_10_available() {
    [[ -x "$1" ]] && "$1" --list-sdks 2>/dev/null | awk '$1 ~ /^10\./ { found = 1 } END { exit !found }'
}

dotnet_command="$(command -v dotnet || true)"
if [[ -n "$dotnet_command" ]] && ! dotnet_10_available "$dotnet_command"; then
    dotnet_command=""
fi
if [[ -z "$dotnet_command" && -n "${DOTNET_ROOT:-}" ]] && dotnet_10_available "$DOTNET_ROOT/dotnet"; then
    dotnet_command="$DOTNET_ROOT/dotnet"
fi
if [[ -z "$dotnet_command" && -x "$HOME/.dotnet/dotnet" ]] && dotnet_10_available "$HOME/.dotnet/dotnet"; then
    dotnet_command="$HOME/.dotnet/dotnet"
fi
if [[ -z "$dotnet_command" ]]; then
    printf 'Missing .NET 10 SDK. Run ./scripts/setup-dotnet-linux.sh or set DOTNET_ROOT to an installation containing SDK 10.\n' >&2
    exit 1
fi

dotnet_directory="$(dirname -- "$dotnet_command")"
if [[ -z "${DOTNET_ROOT:-}" && "$dotnet_command" == "$HOME/.dotnet/dotnet" ]]; then
    export DOTNET_ROOT="$HOME/.dotnet"
fi
export PATH="$dotnet_directory:$HOME/.dotnet/tools:$PATH"

vpk_command="$(command -v vpk || true)"
if [[ -z "$vpk_command" && -x "$HOME/.dotnet/tools/vpk" ]]; then
    vpk_command="$HOME/.dotnet/tools/vpk"
fi
if [[ -z "$vpk_command" ]]; then
    "$dotnet_command" tool install --global vpk
    if [[ -x "$HOME/.dotnet/tools/vpk" ]]; then
        vpk_command="$HOME/.dotnet/tools/vpk"
    else
        vpk_command="$(command -v vpk || true)"
    fi
fi
if [[ -z "$vpk_command" ]]; then
    printf 'Could not locate the Velopack CLI after installing it. Ensure the global .NET tools directory is available.\n' >&2
    exit 1
fi

brew_prefix="${HOMEBREW_PREFIX:-/home/linuxbrew/.linuxbrew}"
if [[ -d "$brew_prefix/bin" ]]; then
    export PATH="$brew_prefix/bin:$brew_prefix/sbin:$PATH"
fi

docker_command="$(command -v docker || true)"
if [[ -z "$docker_command" && -x "$brew_prefix/bin/docker" ]]; then
    docker_command="$brew_prefix/bin/docker"
fi

colima_command="$(command -v colima || true)"
if [[ -z "$colima_command" && -x "$brew_prefix/bin/colima" ]]; then
    colima_command="$brew_prefix/bin/colima"
fi

container_engine=""
container_engine_type=""
if [[ -n "$docker_command" ]]; then
    if "$docker_command" info >/dev/null 2>&1; then
        container_engine="$docker_command"
        container_engine_type="docker"
    elif [[ -n "$colima_command" ]] && "$colima_command" start && "$docker_command" info >/dev/null 2>&1; then
        container_engine="$docker_command"
        container_engine_type="docker"
    fi
fi

podman_command="$(command -v podman || true)"
if [[ -z "$container_engine" && -n "$podman_command" ]] && "$podman_command" info >/dev/null 2>&1; then
    container_engine="$podman_command"
    container_engine_type="podman"
fi

if [[ -z "$container_engine" ]]; then
    printf 'No working Docker or Podman engine is available. Run ./scripts/setup-steamos.sh on SteamOS or ./scripts/setup-linux.sh on a supported Linux distribution.\n' >&2
    exit 1
fi

rm -rf -- "$repo_root/Publish"

"$dotnet_command" publish "$repo_root/src/Sidekick.Avalonia/Sidekick.Avalonia.csproj" \
    --configuration Release \
    --runtime linux-x64 \
    --output "$repo_root/Publish" \
    --self-contained true

mkdir -p "$repo_root/artifacts/appimage"
workspace="$(mktemp -d "$repo_root/artifacts/appimage/.velopack.XXXXXX")"
trap 'rm -rf -- "$workspace"' EXIT
appdir="$workspace/Sidekick.AppDir"
appdir_relative="${appdir#"$repo_root"/}"

"$container_engine" build \
    --file "$repo_root/scripts/appimage/Dockerfile" \
    --tag sidekick-appimage-builder:22.04 \
    "$repo_root"

container_run_args=(run --rm)
if [[ "$container_engine_type" == "podman" ]]; then
    container_run_args+=(--security-opt label=disable)
fi

"$container_engine" "${container_run_args[@]}" \
    --volume "$repo_root:/work" \
    --workdir /work \
    sidekick-appimage-builder:22.04 \
    ./scripts/build-appimage.sh --appdir-output "$appdir_relative" --skip-appimage

release_dir="$workspace/Releases"
"$vpk_command" --yes pack \
    --packId Sidekick \
    --packVersion 1.0.0-local \
    --packDir "$appdir" \
    --channel local \
    --mainExe Sidekick \
    --outputDir "$release_dir"

shopt -s nullglob
appimages=("$release_dir"/*.AppImage)
shopt -u nullglob
if ((${#appimages[@]} != 1)); then
    printf 'Expected one Velopack AppImage in %s, found %s.\n' "$release_dir" "${#appimages[@]}" >&2
    exit 1
fi

chmod +x "${appimages[0]}"
"${appimages[0]}" "$@"