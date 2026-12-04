#!/usr/bin/env bash
set -euo pipefail

project_dir="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")/.." && pwd)"
repo_root="$(cd -- "$project_dir/../.." && pwd)"
node_version="$(tr -d '[:space:]' < "$repo_root/.node-version")"
data_home="${XDG_DATA_HOME:-$HOME/.local/share}"
node_home="$data_home/sidekick/node-v$node_version"

if [[ -x "$node_home/bin/node" && -x "$node_home/bin/npm" ]] && [[ "$("$node_home/bin/node" --version)" == "v$node_version" ]]; then
    export PATH="$node_home/bin:$PATH"
elif ! command -v node >/dev/null 2>&1 || ! command -v npm >/dev/null 2>&1 || [[ "$(node --version)" != "v$node_version" ]]; then
    bash "$repo_root/scripts/setup-node-linux.sh"
    export PATH="$node_home/bin:$PATH"
fi

cd "$project_dir"
exec npm run build