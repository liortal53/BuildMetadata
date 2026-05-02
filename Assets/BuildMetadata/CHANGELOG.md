# Changelog

All notable changes to this package will be documented in this file.

The format is based on [Keep a Changelog](http://keepachangelog.com/en/1.0.0/)
and this project adheres to [Semantic Versioning](http://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added
- `[CustomBuildMetadata]` attribute — mark a class with this attribute to extend `BuildMetadataData` with custom properties.
- **Roslyn source generator** (`BuildMetadata.Generator`) — discovers `[CustomBuildMetadata]` classes at compile time and emits a `partial BuildMetadataData` with `[SerializeField]` backing fields and read-only properties. XML doc comments are forwarded to the generated properties.
- `BuildMetadataData` is now `partial` to support generator output.
- `GitUtility` — extracted Git subprocess logic into a reusable editor utility class.

### Changed
- `Build.Data` renamed to `Build.Metadata`.
- `BuildMetadataProcessor` now constructs a single `BuildMetadataData` object (core fields via constructor, custom fields via reflection) and writes one unified `Resources/BuildMetadata.json`. Previously it wrote separate JSON files per contributor.
- Contributor discovery replaced by `TypeCache.GetTypesWithAttribute<CustomBuildMetadataAttribute>()`.

### Removed
- `IBuildMetadataContributor` — replaced by `[CustomBuildMetadata]`.
- `BuildMetadataContributorBase<T>` — replaced by `[CustomBuildMetadata]`.
- `Build.GetExtension<T>()` — custom fields are now properties on `Build.Metadata` directly.
- Per-contributor `Resources/BuildMetadata_<TypeName>.json` files — all data is in the single `BuildMetadata.json`.

## [1.0.0] - Unreleased

### Added
- `BuildMetadataProcessor` — `IPreprocessBuildWithReport` hook that captures metadata before every build.
- `BuildMetadataData` — Immutable data container with all captured fields (version, Git branch/SHA, timestamp, platform info, etc.).
- `Build` — Static runtime API (`Build.Metadata`, `Build.ClearCache()`).
