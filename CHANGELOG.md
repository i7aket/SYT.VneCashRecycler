# Changelog

## [1.0.0-rc.1] - 2026-03-10

Initial standalone product release candidate.

### Added
- Added the initial standalone `SYT.VneCashRecycler` package layout.
- Added package metadata, release notes, and public README content.
- Added initial unit tests for value objects, serialization, DI registration, and VNE API exception mapping.
- Added a publish workflow with a unit-test gate.
- Added a maintainer section and repository-hosted profile image to the public README.
- Added an embedded integration-test simulator so the integration suite can run without external hardware.
- Added Source Link metadata and symbol package generation for NuGet consumers.

### Changed
- Rebranded the standalone SDK from `Vectis.VneCashRecycler.SDK` to `SYT.VneCashRecycler`.
- Renamed standalone integration tests to `SYT.VneCashRecycler.IntegrationTests`.
- Updated `Vectis` consumers to reference the standalone SDK project instead of compiling the embedded SDK sources.

### Documentation
- Documented installation, registration, configuration, and testing strategy for the standalone SDK.
- Clarified standalone product boundaries and the default embedded integration-test harness.
