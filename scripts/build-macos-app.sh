#!/usr/bin/env bash
# Builds publish/Sidekick.app for this Mac. Set RUNTIME to osx-arm64 or osx-x64 to build for another one.
# Set CODESIGN_IDENTITY to a certificate to keep the macOS permissions between builds. The default is an ad-hoc signature,
# which macOS treats as a new app after every build.
set -euo pipefail

root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
identity="${CODESIGN_IDENTITY:--}"
# Sidekick compares its version to the latest release, so by default it is the release this checkout is based on.
version="${VERSION:-$(git -C "$root" describe --tags --abbrev=0 --match 'v*' | sed 's/^v//')}"
app="$root/publish/Sidekick.app"
runtime="${RUNTIME:-osx-$([[ "$(uname -m)" == arm64 ]] && echo arm64 || echo x64)}"

rm -rf "$app"
mkdir -p "$app/Contents/Resources"
dotnet publish "$root/src/Sidekick.Avalonia/Sidekick.Avalonia.csproj" \
  --configuration Release --runtime "$runtime" --self-contained true \
  -p:DebugType=none -p:Version="$version" -p:AssemblyVersion="$version" \
  -p:FileVersion="$version" -p:InformationalVersion="$version" --output "$app/Contents/MacOS"

# codesign takes folders with a dot in their name next to the executable for broken bundles, so they live in Resources.
for folder in "$app/Contents/MacOS"/*/; do
  name="$(basename "$folder")"
  mv "$app/Contents/MacOS/$name" "$app/Contents/Resources/$name"
  ln -s "../Resources/$name" "$app/Contents/MacOS/$name"
done

iconset="$(mktemp -d)/Sidekick.iconset"
trap 'rm -rf "$(dirname "$iconset")"' EXIT
mkdir "$iconset"
for size in 16 32 128 256; do
  sips -s format png -z "$size" "$size" "$root/src/Sidekick.Avalonia/Assets/favicon.ico" \
    --out "$iconset/icon_${size}x${size}.png" >/dev/null
done
iconutil --convert icns "$iconset" --output "$app/Contents/Resources/Sidekick.icns"

# LSUIElement: no Dock icon, which macOS requires to show the overlay above a fullscreen game.
# NSAllowsLocalNetworking: the web view loads the UI from http://localhost.
cat > "$app/Contents/Info.plist" <<PLIST
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
  <key>CFBundleName</key><string>Sidekick</string>
  <key>CFBundleIdentifier</key><string>io.github.sidekick-poe.sidekick</string>
  <key>CFBundleExecutable</key><string>Sidekick</string>
  <key>CFBundleIconFile</key><string>Sidekick</string>
  <key>CFBundlePackageType</key><string>APPL</string>
  <key>CFBundleShortVersionString</key><string>$version</string>
  <key>CFBundleVersion</key><string>$version</string>
  <key>LSMinimumSystemVersion</key><string>14.0</string>
  <key>LSUIElement</key><true/>
  <key>NSHighResolutionCapable</key><true/>
  <key>NSAppTransportSecurity</key>
  <dict><key>NSAllowsLocalNetworking</key><true/></dict>
</dict>
</plist>
PLIST

codesign --force --deep --sign "$identity" "$app"
codesign --verify --strict "$app"
echo "Built $app"
