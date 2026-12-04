## [3.0.0] - 2026-12-04

- Require dedicated content.signatures CRUD scopes on the signature REST and realtime ACL endpoints. Legacy CMS scopes are no longer accepted by the active module.

## [2.0.1] - 2026-12-04

- Deploy exact signature API and worker images, verify runtime version and route availability.

## [2.0.0] - 2026-12-04

- Replace legacy CMS runtime with corporate email signature management; retain historical database and source for recovery. Scoped realtime invalidation and paginated CRUD.

## [1.5.4] - 2026-12-01

- Backport hosted exact-image builds, host lease, dedicated runner and SLO telemetry; remove automatic deletion of unrelated branches and per-deploy image pruning. Keep production readiness checks and business baseline unchanged.

# Changelog

## [1.2.1] - 2026-11-05

- Actualiza versión SemVer del componente y metadatos del ecosistema Dhole 1.3.1.
- Garantiza despliegues por push en master/develop y preserva las comprobaciones CI.

## [1.2.0] - 2026-11-05

- Incorporates universal Dhole SemVer policy with GitHub Actions checks.
- Synchronizes service assembly metadata with the ecosystem version.
- Adds permanent Codex instructions and coordinated release requirements.
