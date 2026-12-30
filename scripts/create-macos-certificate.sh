#!/usr/bin/env bash
# Creates the self-signed certificate that signs the macOS releases, so that users keep the macOS permissions after an update.
# Run it once: with another certificate, everyone has to allow Sidekick again.
set -euo pipefail

if [[ $# -ne 1 ]]; then
  echo "Usage: $0 <folder outside the repository>" >&2
  exit 1
fi

umask 077
mkdir -p "$1"
folder="$(cd "$1" && pwd)"
certificate="$folder/sidekick-macos.p12"
password="$folder/sidekick-macos-password.txt"
if [[ -e "$certificate" || -e "$password" ]]; then
  echo "$folder already has a certificate." >&2
  exit 1
fi

work="$(mktemp -d)"
trap 'rm -rf "$work"' EXIT
cat > "$work/openssl.cnf" <<CONFIG
[req]
distinguished_name = name
x509_extensions = extensions
prompt = no
[name]
CN = Sidekick
[extensions]
basicConstraints = critical, CA:false
keyUsage = critical, digitalSignature
extendedKeyUsage = critical, codeSigning
CONFIG

openssl rand -hex 24 > "$password"
openssl req -x509 -newkey rsa:2048 -nodes -days 7300 -config "$work/openssl.cnf" \
  -keyout "$work/key.pem" -out "$work/certificate.pem" 2>/dev/null
# The macOS keychain can't import the default encryption of OpenSSL 3.
openssl pkcs12 -export -inkey "$work/key.pem" -in "$work/certificate.pem" -out "$certificate" \
  -passout "file:$password" -certpbe PBE-SHA1-3DES -keypbe PBE-SHA1-3DES -macalg sha1

cat <<TEXT
Created $certificate and $password.
Keep a backup of both files, and add them to the repository secrets:

  openssl base64 -A -in "$certificate" | gh secret set MACOS_CERTIFICATE --repo Sidekick-Poe/Sidekick
  gh secret set MACOS_CERTIFICATE_PASSWORD --repo Sidekick-Poe/Sidekick < "$password"
TEXT
