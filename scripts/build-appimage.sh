#!/usr/bin/env bash
set -euo pipefail

script_dir="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
repo_root="$(cd -- "$script_dir/.." && pwd)"
publish_dir="$repo_root/Publish"
output_file="$repo_root/artifacts/appimage/Sidekick-linux-x64.AppImage"
appdir_output=""
build_appimage=true

usage() {
    printf 'Usage: %s [--publish-dir DIR] [--output FILE] [--appdir-output DIR] [--skip-appimage]\n' "${0##*/}"
}

while (($# > 0)); do
    case "$1" in
        --publish-dir)
            if (($# < 2)); then usage >&2; exit 2; fi
            publish_dir="$2"
            shift 2
            ;;
        --output)
            if (($# < 2)); then usage >&2; exit 2; fi
            output_file="$2"
            shift 2
            ;;
        --appdir-output)
            if (($# < 2)); then usage >&2; exit 2; fi
            appdir_output="$2"
            shift 2
            ;;
        --skip-appimage)
            build_appimage=false
            shift
            ;;
        --help|-h)
            usage
            exit 0
            ;;
        *)
            printf 'Unknown argument: %s\n' "$1" >&2
            usage >&2
            exit 2
            ;;
    esac
done

if [[ "$publish_dir" != /* ]]; then publish_dir="$repo_root/$publish_dir"; fi
if [[ "$output_file" != /* ]]; then output_file="$repo_root/$output_file"; fi
if [[ -n "$appdir_output" && "$appdir_output" != /* ]]; then appdir_output="$repo_root/$appdir_output"; fi

if [[ -n "$appdir_output" && "$appdir_output" != *.AppDir ]]; then
    printf 'The AppDir output path must end in .AppDir: %s\n' "$appdir_output" >&2
    exit 2
fi
if [[ "$build_appimage" == false && -z "$appdir_output" ]]; then
    printf '%s\n' '--skip-appimage requires --appdir-output.' >&2
    exit 2
fi
if [[ -n "$appdir_output" && -e "$appdir_output" ]]; then
    printf 'AppDir output already exists: %s\n' "$appdir_output" >&2
    exit 1
fi

if [[ ! -x "$publish_dir/Sidekick" ]]; then
    printf 'Linux publish output not found at %s. Publish Sidekick.Avalonia for linux-x64 first.\n' "$publish_dir" >&2
    exit 1
fi

if [[ "$(uname -m)" != "x86_64" ]]; then
    printf 'The AppImage recipe currently supports x86_64 Linux builders only (found %s).\n' "$(uname -m)" >&2
    exit 1
fi

required_commands=(convert curl dpkg-query find grep install ldconfig patchelf perl)
for command_name in "${required_commands[@]}"; do
    if ! command -v "$command_name" >/dev/null 2>&1; then
        printf 'Missing build tool: %s. Use the scripts/appimage/Dockerfile builder image.\n' "$command_name" >&2
        exit 1
    fi
done

if ! dpkg-query --show libwebkit2gtk-4.1-0 >/dev/null 2>&1; then
    printf 'The build environment must provide libwebkit2gtk-4.1-0. Use the scripts/appimage/Dockerfile builder image.\n' >&2
    exit 1
fi

xsel_path="$(command -v xsel || true)"
if [[ -z "$xsel_path" ]]; then
    printf 'xsel is missing from the build environment. Use the scripts/appimage/Dockerfile builder image.\n' >&2
    exit 1
fi

webkit_source_dir=""
for candidate in /usr/lib/*/webkit2gtk-4.1 /usr/libexec/webkit2gtk-4.1; do
    if [[ -d "$candidate" && -x "$candidate/WebKitWebProcess" && -x "$candidate/WebKitNetworkProcess" ]]; then
        webkit_source_dir="$candidate"
        break
    fi
done

if [[ -z "$webkit_source_dir" ]]; then
    printf 'Could not locate WebKitGTK 4.1 process binaries in the build environment.\n' >&2
    exit 1
fi

webkit_libraries=()
for library_name in libwebkit2gtk-4.1.so.0 libjavascriptcoregtk-4.1.so.0; do
    library_path="$(ldconfig -p | awk -v library="$library_name" '$1 == library && path == "" { path = $NF } END { print path }')"
    if [[ -z "$library_path" || ! -e "$library_path" ]]; then
        printf 'Could not locate required WebKitGTK library: %s\n' "$library_name" >&2
        exit 1
    fi
    webkit_libraries+=("$library_path")
done

if [[ "$build_appimage" == true ]]; then
    mkdir -p "$(dirname -- "$output_file")"
fi
# Keep linuxdeploy's mutable AppDir off the host bind mount so its GTK plugin
# can stage package-owned files without requiring host-side ownership changes.
workspace="$(mktemp -d "${TMPDIR:-/tmp}/sidekick-appimage.XXXXXX")"
trap 'rm -rf -- "$workspace"' EXIT
appdir="$workspace/Sidekick.AppDir"
mkdir -p "$appdir/usr/bin" "$appdir/usr/libexec/webkit2gtk-4.1" "$appdir/usr/share/applications"
cp -a "$publish_dir/." "$appdir/usr/bin/"
# .NET's optional LTTng provider requires liblttng-ust.so.0, which is not
# available in the Ubuntu 22.04 builder and is not used by Sidekick.
rm -f -- "$appdir/usr/bin/libcoreclrtraceptprovider.so"
cp -a --no-preserve=ownership "$xsel_path" "$appdir/usr/bin/xsel"
cp -a --no-preserve=ownership "$webkit_source_dir/." "$appdir/usr/libexec/webkit2gtk-4.1/"

for resource_dir in /usr/share/webkitgtk-4.1 /usr/share/webkit2gtk-4.1; do
    if [[ -d "$resource_dir" ]]; then
        cp -a --no-preserve=ownership "$resource_dir" "$appdir/usr/share/"
    fi
done

# WebKitGTK needs a GIO TLS module for HTTPS. GLib only finds the host's module
# on Debian-based systems, and newer hosts' modules don't load with this GLib.
gio_tls_module="$(find /usr/lib -path '*/gio/modules/libgiognutls.so' -print -quit)"
if [[ -z "$gio_tls_module" ]]; then
    printf 'The build environment must provide glib-networking. Use the scripts/appimage/Dockerfile builder image.\n' >&2
    exit 1
fi
mkdir -p "$appdir/usr/lib/x86_64-linux-gnu/gio/modules"
cp -a --no-preserve=ownership "$gio_tls_module" "$appdir/usr/lib/x86_64-linux-gnu/gio/modules/"

if ! find "$appdir/usr/libexec/webkit2gtk-4.1" -path '*/injected-bundle/*.so' \( -type f -o -type l \) -print -quit | grep --quiet .; then
    printf 'The WebKitGTK package did not provide an injected bundle shared library.\n' >&2
    exit 1
fi

injected_bundle="$appdir/usr/libexec/webkit2gtk-4.1/injected-bundle/libwebkit2gtkinjectedbundle.so"
injected_bundle_link="$appdir/usr/libexec/webkit2gtk-4.1/libwebkit2gtkinjectedbundle.so"
if [[ ! -f "$injected_bundle" ]]; then
    printf 'The WebKitGTK package did not provide the expected injected bundle: %s\n' "$injected_bundle" >&2
    exit 1
fi
if [[ ! -e "$injected_bundle_link" && ! -L "$injected_bundle_link" ]]; then
    ln -s 'injected-bundle/libwebkit2gtkinjectedbundle.so' "$injected_bundle_link"
fi

desktop_file="$repo_root/scripts/appimage/sidekick.desktop"
icon_file="$repo_root/src/Sidekick.Avalonia/Assets/ExaltedOrb.png"
app_run="$repo_root/scripts/appimage/AppRun"
app_icon="$workspace/sidekick.png"
cp "$desktop_file" "$appdir/usr/share/applications/sidekick.desktop"
mkdir -p "$appdir/usr/share/icons/hicolor/256x256/apps"
convert "$icon_file" -resize 256x256 -gravity center -background none -extent 256x256 "$app_icon"
cp "$app_icon" "$appdir/usr/share/icons/hicolor/256x256/apps/sidekick.png"
cp "$app_icon" "$appdir/sidekick.png"

linuxdeploy_version="1-alpha-20251107-1"
gtk_plugin_commit="7a3fbc31a9e5075073ff8790f26effbac5f84453"
linuxdeploy="$workspace/linuxdeploy-x86_64.AppImage"
gtk_plugin="$workspace/linuxdeploy-plugin-gtk.sh"
curl --fail --location --silent --show-error --retry 3 \
    "https://github.com/linuxdeploy/linuxdeploy/releases/download/$linuxdeploy_version/linuxdeploy-x86_64.AppImage" \
    --output "$linuxdeploy"
curl --fail --location --silent --show-error --retry 3 \
    "https://raw.githubusercontent.com/linuxdeploy/linuxdeploy-plugin-gtk/$gtk_plugin_commit/linuxdeploy-plugin-gtk.sh" \
    --output "$gtk_plugin"
chmod +x "$linuxdeploy" "$gtk_plugin"
ln -s "$gtk_plugin" "$workspace/linuxdeploy-plugin-gtk"

linuxdeploy_args=(
    --appdir "$appdir"
    --custom-apprun "$app_run"
    --desktop-file "$desktop_file"
    --icon-file "$app_icon"
    --plugin gtk
    --executable "$appdir/usr/bin/Sidekick"
    --executable "$appdir/usr/bin/xsel"
    --executable "$appdir/usr/libexec/webkit2gtk-4.1/WebKitWebProcess"
    --executable "$appdir/usr/libexec/webkit2gtk-4.1/WebKitNetworkProcess"
)

if [[ -x "$appdir/usr/libexec/webkit2gtk-4.1/WebKitGPUProcess" ]]; then
    linuxdeploy_args+=(--executable "$appdir/usr/libexec/webkit2gtk-4.1/WebKitGPUProcess")
fi

for library_path in "${webkit_libraries[@]}"; do
    linuxdeploy_args+=(--library "$library_path")
done

while IFS= read -r -d '' native_library; do
    linuxdeploy_args+=(--library "$native_library")
done < <(find "$appdir/usr/bin" -type f \( -name '*.so' -o -name '*.so.*' \) -print0)

while IFS= read -r -d '' injected_bundle; do
    linuxdeploy_args+=(--library "$injected_bundle")
done < <(find "$appdir/usr/libexec/webkit2gtk-4.1" -path '*/injected-bundle/*.so' \( -type f -o -type l \) -print0)

output_name="$(basename -- "$output_file")"
(
    cd "$workspace"
    PATH="$workspace:$PATH" \
        DEPLOY_GTK_VERSION=3 \
        APPIMAGE_EXTRACT_AND_RUN=1 \
        "$linuxdeploy" "${linuxdeploy_args[@]}"
)

webkit_bundled_library="$(find "$appdir/usr" -type f -name 'libwebkit2gtk-4.1.so.0' -print -quit)"
if [[ -z "$webkit_bundled_library" ]]; then
    printf 'Could not find the bundled libwebkit2gtk-4.1.so.0 to patch its subprocess path.\n' >&2
    exit 1
fi

# Production WebKitGTK builds use their compiled-in Debian libexec path;
# WEBKIT_EXEC_PATH is only honored by development builds.
if ! perl -0777 -pi -e '
    my $system_path = "/usr/lib/x86_64-linux-gnu/webkit2gtk-4.1";
    my $appdir_path = "./usr/libexec/webkit2gtk-4.1";
    my $replacement = $appdir_path . ("\0" x (length($system_path) - length($appdir_path)));
    my $matches = s{\Q$system_path\E}{$replacement}ge;
    die "The WebKitGTK library does not contain its expected Debian subprocess path.\n" unless $matches;
' "$webkit_bundled_library"; then
    printf 'Could not patch the WebKitGTK subprocess path in %s.\n' "$webkit_bundled_library" >&2
    exit 1
fi

if grep --binary-files=text --fixed-strings --quiet '/usr/lib/x86_64-linux-gnu/webkit2gtk-4.1' "$webkit_bundled_library"; then
    printf 'The Debian WebKitGTK subprocess path remains in %s after patching.\n' "$webkit_bundled_library" >&2
    exit 1
fi

if find "$appdir/usr" \( -type f -o -type l \) \
    \( -name 'libc.so.6' -o -name 'ld-linux-x86-64.so.2' -o -name 'libm.so.6' -o -name 'libpthread.so.0' -o -name 'libdl.so.2' -o -name 'librt.so.1' \) \
    -print -quit | grep --quiet .; then
    printf 'linuxdeploy copied glibc into the AppDir; refusing to create a non-portable AppImage.\n' >&2
    exit 1
fi

if [[ -n "$appdir_output" ]]; then
    mkdir -p "$(dirname -- "$appdir_output")"
    cp -a --no-preserve=ownership,timestamps "$appdir" "$appdir_output"
    chmod +x "$appdir_output/AppRun"
    printf 'Created AppDir %s\n' "$appdir_output"
fi

if [[ "$build_appimage" == false ]]; then
    exit 0
fi

(
    cd "$workspace"
    PATH="$workspace:$PATH" \
        APPIMAGE_EXTRACT_AND_RUN=1 \
        OUTPUT="$output_name" \
        "$linuxdeploy" --appdir "$appdir" --output appimage
)

if [[ ! -s "$workspace/$output_name" ]]; then
    printf 'linuxdeploy did not create the expected AppImage: %s\n' "$workspace/$output_name" >&2
    exit 1
fi

install -m 755 "$workspace/$output_name" "$output_file"
printf 'Created %s\n' "$output_file"