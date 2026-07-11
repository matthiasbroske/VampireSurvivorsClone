# VampireSurvivorsClone
<p align="center">
  <kbd>
    <img src="https://github.com/matthiasbroske/VampireSurvivorsClone/assets/82914350/03974781-70b2-45ed-bbd6-7148efcebbd7" alt="Demo"/>
  </kbd>
</p>

## About
A Vampire Survivors inspired mobile game built from scratch in Unity 6 (6000.3 LTS), with a store-compliant Android release pipeline.

### Features
- 20+ upgradeable weapons and abilities
- 4 unique enemy types and 2 bosses
- Level up system
- Object pools for monsters, projectiles, items, chests, damage text, etc.
- Infinite background shader
- Mobile and PC input support (Input System)
- Enemy spawn chance/rate keyframe system
- ScriptableObjects for straightforward character and level design
- English/简体中文/繁體中文 localization (Unity Localization + Addressables)

## Requirements
- **Unity 6000.3 LTS** (developed on 6000.3.19f1) with **Android Build Support** (including OpenJDK and Android SDK & NDK Tools) for Android builds
- No third-party SDKs, plugins, or paid assets — a plain clone + open works out of the box

## Getting Started (first time with Unity)
1. Install [Unity Hub](https://unity.com/download), then from **Installs → Install Editor** pick **6000.3 LTS** and tick *Android Build Support* (with its OpenJDK + SDK/NDK sub-modules).
2. Clone this repository and add the folder in Unity Hub via **Projects → Add**.
3. Open the project (first import takes a few minutes — there is a large CJK font atlas).
4. Open `Assets/Scenes/Game/Main Menu.unity` and press **Play**.

### Controls
- **Move**: Left Joystick/WASD/Arrow Keys
- **Use items**: Right DPad/ZXCV/1234

## Running the Tests
**In the editor:** Window → General → Test Runner → *EditMode* → Run All.

**Headless (CLI):**
```bash
/path/to/Unity -batchmode -nographics -projectPath . \
  -runTests -testPlatform EditMode -testResults results.xml
```
Parse `results.xml` for the outcome — an empty run also exits 0.

## Building for Android
Player configuration lives in [`Assets/Editor/Scripts/BuildTools.cs`](Assets/Editor/Scripts/BuildTools.cs) and is applied by the build itself: IL2CPP, ARM64-only, target SDK 36 / min SDK 26, app bundle output.

**In the editor:** run the build config first via the CLI method below once (or File → Build Profiles → Android after checking Player Settings match), then Build.

**Headless (CLI):**
```bash
/path/to/Unity -batchmode -nographics -quit -projectPath . \
  -buildTarget Android -executeMethod BuildTools.BuildAndroid -logFile build.log
```
The `.aab` lands in `Builds/Android/`. Grep the log for `error CS` — batchmode exit codes are unreliable.

### Signing
Without configuration the AAB is **debug-signed** (installable locally, not uploadable to Google Play). To sign with an upload keystore, export all four environment variables before building — a partial set aborts the build rather than silently falling back:

| Variable | Meaning |
| --- | --- |
| `UNITY_KEYSTORE_PATH` | Absolute path to the `.keystore` file |
| `UNITY_KEYSTORE_PASS` | Keystore password |
| `UNITY_KEYALIAS_NAME` | Key alias |
| `UNITY_KEYALIAS_PASS` | Alias password |

### Verifying a build
```bash
scripts/verify-aab.sh [path/to.aab] [unity-editor-root]
```
Asserts target/min SDK, package id, version code, `appCategory=game`, predictive-back declaration, ARM64-only libs, 16 KB ELF page alignment, and the absence of ad/notification permissions and stray SDK classes.

## Continuous Integration
[`.github/workflows/ci.yml`](.github/workflows/ci.yml) always runs license-free static checks (package manifest validation + a guard against unguarded `UnityEditor` references in runtime code). The EditMode-test and Android-build jobs run only when a `UNITY_LICENSE` secret is configured — without it they self-skip and the pipeline stays green. Optional secrets: `UNITY_EMAIL`/`UNITY_PASSWORD` and the four `UNITY_KEYSTORE_*` values for release signing.

## Project Structure
| Path | Contents |
| --- | --- |
| `Assets/Scenes/Game/` | `Main Menu` and `Level 1` (the build scenes) |
| `Assets/Scenes/Character Set Generation/` | Editor-only utility scene that regenerates `Assets/Fonts/CharacterSet.txt` from the string tables |
| `Assets/Scripts/` | All gameplay code (`Vampire` namespace, no asmdefs) |
| `Assets/Editor/Scripts/` | Property drawers + `BuildTools` |
| `Assets/Editor/Tests/` | EditMode NUnit suite |
| `Assets/Blueprints/` | ScriptableObject design data (characters, levels, monsters, collectables) |
| `Assets/Localization/` | Locales and string/asset tables (EN, 简体, 繁體) |
| `Assets/AddressableAssetsData/` | Addressables groups/settings (localization content) |
| `Assets/Shaders/` | Custom built-in-RP shaders (infinite tiling background, dissolve, wipe) |
| `Assets/TextMesh Pro/` | TMP essentials + CJK font asset built from `CharacterSet.txt` |
| `scripts/` | `verify-aab.sh`, `check-editor-refs.py` |

## Packages
Top-level dependencies (Unity 6000.3 resolves the exact versions in `Packages/packages-lock.json`): Input System, Localization (pulls Addressables 2.x), uGUI 2 (includes TextMeshPro), 2D + Development feature sets, Android Logcat, Test Framework, Rider/Visual Studio integration.

## Credit
### Art
- [Kenney](https://www.kenney.nl/assets)
- [Bonsaiheldin](https://opengameart.org/content/gold-treasure-icons-16x16)
### Fonts
- [Noto Sans CJK TC](https://fonts.google.com/noto/specimen/Noto+Sans+TC/about)
