#!/bin/sh
# Builds the plugin for each supported Jellyfin version and packs the zips into dist/.
set -eu
cd "$(dirname "$0")"

name=Jellyfin.Plugin.PasswordResetNotice
time=$(date -u +%Y-%m-%dT%H:%M:%SZ)

rm -rf dist
mkdir dist
dotnet build -c Release "$name"

pack() { # <.NET version> <plugin version> <oldest Jellyfin version>
    folder="dist/$2"
    mkdir "$folder"
    cp "$name/bin/Release/$1/$name.dll" "$folder/"
    sed "s/@VERSION@/$2/; s/@ABI@/$3/; s/@TIME@/$time/" meta.json > "$folder/meta.json"
    (cd "$folder" && zip -q "../password-reset-notice_$2.zip" "$name.dll" meta.json)
    rm -r "$folder"
}

pack net9.0 1.0.0.11 10.11.0.0
pack net10.0 1.0.0.12 12.0.0.0

ls dist
