#!/bin/sh
# A kiadás csatolt fájljai a release mappába: a két PDF és a feladatok fájljai egy zipben.
# A zip a legutóbbi commitból készül, ezért commit után futtasd.
# használat: sh tools/release.sh 0.11.2
set -e
cd "$(dirname "$0")/.."
VERSION="$1"
[ -n "$VERSION" ] || { echo "használat: sh tools/release.sh <verzió>" >&2; exit 1; }
sh tools/build.sh
rm -rf release && mkdir release
cp aspnet-notes.pdf "release/AspNetCoreWebApiNotes2026ByJZv$VERSION.pdf"
cp aspnet-appendices.pdf "release/AspNetCoreWebApiExtras2026ByJZv$VERSION.pdf"
git archive --format=zip -o "release/AspNetCoreWebApiFiles2026ByJZv$VERSION.zip" HEAD data
ls -l release
