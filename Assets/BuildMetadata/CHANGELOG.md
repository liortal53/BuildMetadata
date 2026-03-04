# Changelog

All notable changes to this package will be documented in this file.

The format is based on [Keep a Changelog](http://keepachangelog.com/en/1.0.0/)
and this project adheres to [Semantic Versioning](http://semver.org/spec/v2.0.0.html).

## [1.0.0] - Unreleased

### Added
- Initial release.
- `BuildInfoUpdater` — `IPreprocessBuildWithReport` hook that captures metadata before every build.
- `BuildInfoData` — ScriptableObject container with all captured fields (version, Git branch/SHA, timestamp, platform info, etc.).
- `IBuildInfoContributor` / `BuildInfoContributorBase` — extensibility API for custom metadata contributors.
