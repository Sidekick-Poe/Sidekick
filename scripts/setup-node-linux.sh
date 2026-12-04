#!/usr/bin/env bash
set -euo pipefail

script_dir="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
repo_root="$(cd -- "$script_dir/.." && pwd)"
node_version="$(tr -d '[:space:]' < "$repo_root/.node-version")"

if [[ ! "$node_version" =~ ^[0-9]+\.[0-9]+\.[0-9]+$ ]]; then
    printf 'Invalid Node.js version in %s: %s\n' "$repo_root/.node-version" "$node_version" >&2
    exit 1
fi

case "$(uname -m)" in
    x86_64) node_arch="x64" ;;
    aarch64|arm64) node_arch="arm64" ;;
    *) printf 'Unsupported architecture for the user-local Node.js setup: %s\n' "$(uname -m)" >&2; exit 1 ;;
esac

archive="node-v${node_version}-linux-${node_arch}.tar.xz"
data_home="${XDG_DATA_HOME:-$HOME/.local/share}"
install_root="$data_home/sidekick"
install_dir="$install_root/node-v$node_version"

if [[ -x "$install_dir/bin/node" ]] && [[ "$("$install_dir/bin/node" --version)" == "v$node_version" ]] && [[ -x "$install_dir/bin/npm" ]]; then
    printf 'Node.js v%s is already installed at %s\n' "$node_version" "$install_dir"
    exit 0
fi

if [[ -e "$install_dir" ]]; then
    printf 'The target path exists but is not a valid Node.js v%s installation: %s\n' "$node_version" "$install_dir" >&2
    printf 'Move that directory aside and rerun this script.\n' >&2
    exit 1
fi

mkdir -p "$install_root"
temporary_dir="$(mktemp -d "$install_root/.node-install.XXXXXX")"
trap 'rm -rf -- "$temporary_dir"' EXIT

base_url="https://nodejs.org/dist/v${node_version}"
curl --fail --location --silent --show-error --retry 3 "$base_url/$archive" --output "$temporary_dir/$archive"
curl --fail --location --silent --show-error --retry 3 "$base_url/SHASUMS256.txt" --output "$temporary_dir/SHASUMS256.txt"

if ! checksum="$(awk -v archive="$archive" '$2 == archive { print $1; found = 1 } END { if (!found) exit 1 }' "$temporary_dir/SHASUMS256.txt")"; then
    printf 'Could not find a SHA-256 checksum for %s in the official Node.js manifest.\n' "$archive" >&2
    exit 1
fi

printf '%s  %s\n' "$checksum" "$temporary_dir/$archive" | sha256sum --check --status
mkdir "$temporary_dir/runtime"
tar -xJf "$temporary_dir/$archive" --strip-components=1 -C "$temporary_dir/runtime"

if [[ "$("$temporary_dir/runtime/bin/node" --version)" != "v$node_version" ]]; then
    printf 'Downloaded Node.js archive did not contain the pinned version v%s.\n' "$node_version" >&2
    exit 1
fi

mv "$temporary_dir/runtime" "$install_dir"
printf 'Installed Node.js v%s (npm %s) at %s\n' \
    "$node_version" "$($install_dir/bin/npm --version)" "$install_dir"