# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2026-07-10

### Changed
- Ported the project from Unity 2021.3.21f1 to Unity 6000.3.19f1 LTS.
- Upgraded packages across the Unity 6 boundary: Input System 1.19, Localization 1.5 (Addressables 2.9), uGUI 2.0 (TextMeshPro merged in), Test Framework 1.6; refreshed the vendored TextMesh Pro essentials in place, preserving all asset GUIDs.
- Migrated Addressables data from 1.19 to 2.x (removed the unsupported "Built In Data" group) and enabled content builds as part of player builds.
- Android release configuration: IL2CPP, ARM64-only, target SDK 36 (Google Play 2026 requirement), min SDK 26, Minimal managed stripping, `appCategory=game`, predictive-back support, classic Activity entry point, App Bundle output.
- Application identity set to `com.agentalabs.vampiresurvivors` / "Vampire Survivors Clone" 1.0.0 (versionCode 2).
- Character ownership now persists via `PlayerPrefs` (`SaveData`) instead of mutating `CharacterBlueprint` assets at runtime, which never persisted in player builds; coin balance writes clamp at zero and flush immediately.
- Scene transitions load scenes by name instead of build index.
- Rigidbody2D `velocity`/`drag` API renames applied (`linearVelocity`/`linearDamping`); particle emission toggled through `emission.enabled`.

### Added
- `BuildTools` editor entry points for headless Android configuration and AAB builds, with upload-keystore configuration read from `UNITY_KEYSTORE_*` environment variables and debug signing as the fallback.
- `Assets/link.xml` preserving `Vampire.*` against IL2CPP stripping (ability upgrade discovery relies on reflection).
- EditMode test suite: save-data round-trip/clamping/ownership, character exp-tier invariants, upgrade description formatting, spatial hash grid queries, and a localization-table contract check covering every key referenced from code.
- GitHub Actions pipeline: license-free static checks always run; game-ci EditMode-test and Android-build jobs self-skip until a `UNITY_LICENSE` secret exists.
- `scripts/verify-aab.sh` (manifest/ABI/16 KB-alignment/permission checks) and `scripts/check-editor-refs.py` (player-build guard).

### Removed
- Deprecated and unused packages: Collab Proxy, VS Code integration, standalone TextMeshPro, Timeline, Visual Scripting, Unity Analytics module, mobile notifications, Adaptive Performance (no provider was configured), plus unused engine modules.
- Legacy Unity services startup hooks (`m_InitializeOnStartup`) that caused engine telemetry requests in builds.
- Unreferenced test scaffolding (`MiscTesting`) and dead `using` directives.

### Fixed
- Purchased characters are remembered across sessions in player builds.
- Compile is warning-free on Unity 6000.3.
