#!/usr/bin/env bash
# Verifies a built AAB meets the Google Play compliance bar:
# manifest identity/SDK levels, single-ABI arm64, 16 KB ELF alignment, no unexpected permissions.
# Usage: scripts/verify-aab.sh [path/to.aab] [unity-editor-root]
set -euo pipefail

AAB="${1:-Builds/Android/vampire-survivors-clone.aab}"
EDITOR="${2:-/Applications/Unity/Hub/Editor/6000.3.19f1-arm64}"
PLAYER="$EDITOR/PlaybackEngines/AndroidPlayer"
JAVA="$PLAYER/OpenJDK/bin/java"
BUNDLETOOL=$(ls "$PLAYER"/Tools/bundletool-all-*.jar | head -1)
READELF=$(find "$PLAYER/NDK/toolchains" -name llvm-readelf | head -1)

EXPECTED_PACKAGE="com.agentalabs.vampiresurvivors"
EXPECTED_TARGET_SDK="36"
EXPECTED_MIN_SDK="26"

fail() { echo "FAIL: $1" >&2; exit 1; }
pass() { echo "  ok: $1"; }

[ -f "$AAB" ] || fail "AAB not found: $AAB"
echo "== verifying $AAB"

echo "[1/5] manifest"
MANIFEST=$("$JAVA" -jar "$BUNDLETOOL" dump manifest --bundle="$AAB")
echo "$MANIFEST" | grep -q "package=\"$EXPECTED_PACKAGE\"" || fail "package id != $EXPECTED_PACKAGE"
pass "package id"
echo "$MANIFEST" | grep -q "targetSdkVersion=\"$EXPECTED_TARGET_SDK\"" || fail "targetSdkVersion != $EXPECTED_TARGET_SDK"
pass "targetSdkVersion $EXPECTED_TARGET_SDK"
echo "$MANIFEST" | grep -q "minSdkVersion=\"$EXPECTED_MIN_SDK\"" || fail "minSdkVersion != $EXPECTED_MIN_SDK"
pass "minSdkVersion $EXPECTED_MIN_SDK"
# bundletool dumps appCategory as its enum ordinal; 0 == game.
echo "$MANIFEST" | grep -qE 'appCategory="(game|0)"' || fail "android:appCategory=game missing"
pass "appCategory game"
echo "$MANIFEST" | grep -q 'enableOnBackInvokedCallback="true"' || fail "enableOnBackInvokedCallback missing (back key dies on Android 16)"
pass "predictive back declared"
echo "$MANIFEST" | grep -q 'debuggable="true"' && fail "debuggable build"
pass "not debuggable"
for PERM in com.google.android.gms.permission.AD_ID android.permission.POST_NOTIFICATIONS; do
  echo "$MANIFEST" | grep -q "$PERM" && fail "unexpected permission: $PERM"
done
pass "no AD_ID / POST_NOTIFICATIONS permissions"
# INTERNET is auto-added by Unity because Addressables links the UnityWebRequest modules; not a Play data-safety item.
echo "$MANIFEST" | grep -q "android.permission.INTERNET" && echo "  note: INTERNET permission present (UnityWebRequest modules)"

echo "[2/5] ABIs"
LIBS=$(unzip -l "$AAB" | grep -oE "base/lib/[a-z0-9_-]+/" | sort -u)
[ "$LIBS" = "base/lib/arm64-v8a/" ] || fail "unexpected ABI set: $LIBS"
pass "arm64-v8a only"

echo "[3/5] 16 KB ELF alignment"
WORK=$(mktemp -d)
trap 'rm -rf "$WORK"' EXIT
unzip -q "$AAB" "base/lib/arm64-v8a/*.so" -d "$WORK"
for SO in "$WORK"/base/lib/arm64-v8a/*.so; do
  BAD=0
  while read -r ALIGN; do
    [ -n "$ALIGN" ] && [ $(( ALIGN )) -lt $(( 0x4000 )) ] && BAD=1
  done < <("$READELF" -l "$SO" | awk '/^  LOAD/ {print $NF}')
  [ "$BAD" = "0" ] || fail "$(basename "$SO") has LOAD segments under 0x4000 alignment"
  pass "$(basename "$SO") LOAD aligned >= 0x4000"
done

echo "[4/5] versionCode"
echo "$MANIFEST" | grep -q 'versionCode="2"' || fail "versionCode != 2"
pass "versionCode 2"

echo "[5/5] dex residue scan"
unzip -q "$AAB" "base/dex/*" -d "$WORK" 2>/dev/null || true
if ls "$WORK"/base/dex/*.dex >/dev/null 2>&1; then
  for BAD_SDK in "com/unity3d/ads" "com/unity3d/services/ads" "com/google/firebase" "com/ironsource"; do
    if strings "$WORK"/base/dex/*.dex | grep -q "$BAD_SDK"; then fail "dead SDK residue in dex: $BAD_SDK"; fi
  done
  pass "no ads/analytics SDK residue in dex"
else
  pass "no dex extracted (skipped residue scan)"
fi

echo "== AAB verification PASSED"
