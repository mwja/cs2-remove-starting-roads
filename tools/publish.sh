#!/usr/bin/env bash
# Upload to Paradox Mods with the game's ModPublisher. Same approach as Architecte's tools/publish.sh.
#
#   tools/publish.sh [Publish|NewVersion|Update|Check]   (default: Publish = first upload)
#
# Check builds, stages and validates the listing offline: no login, no upload.
# The others ask for your Paradox email and password, passed through a temporary
# file readable only by you and deleted on exit.
set -euo pipefail

CMD="${1:-Publish}"
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
PUB="$HOME/.local/share/Steam/steamapps/common/Cities Skylines II/Cities2_Data/Content/Game/.ModdingToolchain/ModPublisher/ModPublisher.dll"
DOTNET="${DOTNET:-$HOME/.dotnet/dotnet}"
export DOTNET_ROOT="${DOTNET_ROOT:-$HOME/.dotnet}" DOTNET_ROLL_FORWARD=Major
CONFIG=Properties/PublishConfiguration.xml
STAGE=artifacts/deploy/RemoveStartingRoads

case "$CMD" in Publish|NewVersion|Update|Check) ;; *) echo "Unknown command '$CMD' (Publish, NewVersion, Update or Check)" >&2; exit 1 ;; esac
[[ -f "$PUB" ]] || { echo "ModPublisher not found. Install the Modding Toolchain from the game (Options > Modding)." >&2; exit 1; }
cd "$ROOT"

VERSION="$(sed -n 's:.*<Version>\(.*\)</Version>.*:\1:p' RemoveStartingRoads.csproj)"
grep -q "<ModVersion Value=\"$VERSION\"" "$CONFIG" || { echo "ModVersion in $CONFIG doesn't match the csproj ($VERSION)" >&2; exit 1; }

echo "== Building $VERSION"
"$DOTNET" build RemoveStartingRoads.csproj -c Release -nologo -v quiet
mkdir -p "$STAGE"
cp bin/Release/RemoveStartingRoads.dll "$STAGE/"

if [[ "$CMD" == Check ]]; then
  # Update with an empty ModId stops at validation, before any login or network call.
  TMPCFG="$(mktemp)"; trap 'rm -f "$TMPCFG"' EXIT
  sed 's:<ModId Value="[^"]*" />:<ModId Value="" />:' "$CONFIG" > "$TMPCFG"
  echo "== Validating (the only complaint should be: ModId must be set)"
  "$DOTNET" "$PUB" Update "$TMPCFG" -c "$STAGE" -v || true
  exit 0
fi

read -r -p "Paradox account email: " EMAIL
read -r -s -p "Paradox account password: " PASS; echo
CRED="$(mktemp)"; chmod 600 "$CRED"
trap 'rm -f "$CRED"' EXIT
printf '%s\n%s\n' "$EMAIL" "$PASS" > "$CRED"
unset PASS

echo "== ModPublisher $CMD"
"$DOTNET" "$PUB" "$CMD" "$CONFIG" -c "$STAGE" --noAutoLogin -l "$CRED" -v

echo
echo "Done. After a first Publish, put the printed Id in ModId in $CONFIG."
echo "Delete the local copy from the game's Mods folder before subscribing, so it doesn't load twice."
