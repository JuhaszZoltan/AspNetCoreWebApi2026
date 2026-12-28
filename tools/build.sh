#!/bin/sh
# A jegyzet és a kiegészítők PDF-jének elkészítése.
# használat: sh tools/build.sh
set -e
cd "$(dirname "$0")/.."
sh tools/pdf/build_collection.sh aspnet-notes.md \
  "ASP.NET Core Web API" "Jegyzet és feladatgyűjtemény a backend-vizsgarészekhez" "ASP.NET Core Web API"
echo "kész: aspnet-notes.pdf"
sh tools/pdf/build_collection.sh aspnet-appendices.md \
  "ASP.NET Core Web API: kiegészítők" "Hibaelhárítás, MySQL, Minimal API, JWT, közzététel, munkahelyi API" "ASP.NET Core Web API: kiegészítők"
echo "kész: aspnet-appendices.pdf"
