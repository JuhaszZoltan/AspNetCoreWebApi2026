#!/bin/sh
# A kiadás csatolt fájljai a release mappába: a két PDF, a feladatok fájljai és a mintaprogramok egy-egy zipben.
# A zipek a legutóbbi commitból készülnek, ezért commit után futtasd.
# használat: sh tools/release.sh 0.11.2
set -e
cd "$(dirname "$0")/.."
VERSION="$1"
[ -n "$VERSION" ] || { echo "használat: sh tools/release.sh <verzió>" >&2; exit 1; }
# a PDF hivatkozásai a kiadás címkéjére mutatnak
NOTES_REF="v$VERSION" sh tools/build.sh
rm -rf release && mkdir release
cp aspnet-notes.pdf "release/AspNetCoreWebApiNotes2026ByJZv$VERSION.pdf"
cp aspnet-appendices.pdf "release/AspNetCoreWebApiExtras2026ByJZv$VERSION.pdf"
git archive --format=zip -o "release/AspNetCoreWebApiFiles2026ByJZv$VERSION.zip" HEAD data
git archive --format=zip -o "release/AspNetCoreWebApiSamples2026ByJZv$VERSION.zip" HEAD samples
ls -l release
