#!/usr/bin/env bash
set -euo pipefail

# Creates a source archive that excludes build outputs and the local SQLite DB/uploads.

out="${1:-Sibers.ProjectManager-src.zip}"

rm -f "$out"

zip -r "$out" . \
  -x "*.zip" \
  -x "*.DS_Store" \
  -x ".git/*" \
  -x "*/bin/*" \
  -x "*/obj/*" \
  -x "src/Sibers.ProjectManager.Web/App_Data/*"

echo "Created archive: $out"

