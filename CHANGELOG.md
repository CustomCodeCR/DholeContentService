## [4.0.4] - 2026-12-15

- Align component and native build metadata with coordinated Dhole 7.9.5 recovery; preserve existing application behavior and require CI/staging before production promotion.

## [4.0.3] - 2026-12-14

- Add functional worker readiness from real outbox processing cycles and existing native health checks; publish a bounded local snapshot without exposing network ports. CI and staging pending.

## [4.0.2] - 2026-12-13

- Align HTTP/1 and HTTP/2 request header limits with the bounded 128 KiB granular JWT budget used by Gateway and Auth. Retain all existing authorization, realtime and request body limits. CI/staging pending.

## [4.0.1] - 2026-12-13 (reconciliation candidate)

- Retain master signature-only runtime, persisted signature repository, outbox and deployment history; preserve candidate six independent signature scopes, transactional audit and route inventory guards. Master code changes are already represented or superseded by the reviewed candidate. CI and coordinated staging pending.

## [4.0.0] - 2026-12-12 (partial candidate; not deployable)

- Batch 42: require Content-specific machine route inventory capability and explicit authentication; reject human, legacy, wildcard and conflicting subject claims. Preserve all six signature scopes, optimistic revisions and outbox behavior; retired CMS remains disabled. Included in the unpublished 4.0.0 breaking release; coordinated staging pending.

- Breaking: independent signature list, detail, create, edit, delete and realtime subscription scopes. Preserve existing list-view prerequisite on writes and subscriptions, optimistic revision checks and outbox events. Retired CMS endpoints remain disabled. Coordinated Auth and Web validation required.

## [3.0.0] - 2026-12-04

- Require dedicated content.signatures CRUD scopes on the signature REST and realtime ACL endpoints. Legacy CMS scopes are no longer accepted by the active module.

## [2.0.1] - 2026-12-04

- Correct Docker image names to match Compose, recreate both Content processes, verify exact runtime image IDs, authenticated route availability and runtime module/version.
- Preserve the production artifact verification and remove branch deletion from deployment.

## [2.0.0] - 2026-12-04 · DH-20261204-SIGNATURES-ONLY-2000

- Breaking: retire legacy CMS endpoints and background work; persist corporate email signatures in PostgreSQL with optimistic revisions, audit and scoped realtime list invalidation. Historical data and code retained for rollback.

## [1.5.4] - 2026-12-01

- Backport hosted exact-image builds, host lease, dedicated runner and SLO telemetry; remove automatic deletion of unrelated branches and per-deploy image pruning. Keep production readiness checks and business baseline unchanged.

## [1.5.3] - 2026-12-01

- Offload staging image build and existing predeploy tests to GitHub-hosted CI, verify exact commit artifacts and retain existing host lease and runtime validation. Candidate only; production unchanged.

## [1.5.2] - 2026-12-01

- Route staging/production jobs to dedicated runner pools, coordinate shared host deployment leases and remove per-deploy image pruning. Preserve health checks, migrations and runtime contracts.

## [1.5.1] - 2026-12-01

- Use persistent local base-image and BuildKit cache on automatic staging deployments; refresh upstream base images on manual runs. Bound infrastructure clone and pre-deployment image builds. Preserve existing health and migration checks, and record end-to-end 300-second SLO including runner queue when available.

## [1.5.0] - 2026-11-14 (API Manager discovery)

- MINOR: catálogo interno de rutas de Content protegido por JWT y alcance integrations.thirdparty.manage.
- Global Dhole 1.56.0, preserva CMS, multimedia y realtime.

# Changelog

## [1.4.0] - 2026-11-09 (NotificationsHub universal realtime pilot; candidate)

- MINOR: retain domain Outbox/REST producer and scoped access under the existing NotificationsHub delivery model; CustomCodeFramework untouched.
- Ecosystem candidate 1.14.0 / 16 Dhole repositories, release `rt-20261107-01` in isolated branch `feature/rt-notificationshub-20261109-01`.
- Staging deployment, operational audit and final integration remain pending. Production flags OFF.


## [1.3.6] - 2026-11-08 (Dhole realtime coordinated hardening)

- PATCH 1.13.15 ecosystem release alignment with F2/F6 AOF read-only checks and F10 branch-preservation fix. Service candidate unchanged; realtime flags OFF and gates F6–F10 not formally approved.



## [1.3.5] - 2026-11-08 (F9 review candidate)

- PATCH SemVer global 1.13.14 para excepción F3 en revisión de F9. Mantiene gates formales, flags OFF y prohibición de despliegue hasta verificar staging y durabilidad.



## [1.3.4] - 2026-11-08 (candidate F3)

- PATCH de versión global 1.13.13 por validación WSS automatizada en Gateway. Sin cambios funcionales en Content ni despliegue.



## [1.3.3] - 2026-11-08 (F6/F9 staging-audit candidate)

- Sincroniza Dhole Realtime `rt-20261107-01` a versión global `1.13.12` tras incorporar auditoría real de persistencia en staging. PATCH 1.3.2 → 1.3.3; no modifica rutas, eventos, datos, contratos REST ni flags. No se fusiona hasta completar gates formales.



## [1.3.2] - 2026-11-08 (candidato F9, sin publicar)

- Sincroniza release global `rt-20261107-01` a `1.13.11` tras resolver los hallazgos de CI de Config, Reports y Gateway. Bump PATCH de DholeContentService `1.3.1` a `1.3.2`, sin modificar REST, eventos, precios ni datos; flags realtime OFF y PR F9 aún DRAFT.



## [1.3.1] - 2026-11-08 (candidato F9, sin publicación)

- Sincroniza metadatos de versión global del batch Dhole Realtime `rt-20261107-01` a `1.13.10`; actualización PATCH independiente de DholeContentService `1.3.0` → `1.3.1`. No cambia contratos REST, datos, lógica de negocio ni flags; requiere gates F0–F8 y CI de SHA final antes de merge.


- F6.13 (candidato): snapshots REST mínimos de menú y configuración (Id/IsActive e Id/IsPublic), autorización Content.View intacta; no se divulgan site keys, contenido inédito ni valores de ajustes.


## [1.3.0] - 2026-11-08 (candidato F6.13, NO LIBERADO)

- F6.13: eventos mínimos de cambios en contenidos, menús de navegación y configuraciones del sitio integrados en el mismo EF SaveChanges del Outbox existente.
- Evento independiente por recurso y stream dedicado; no transmite credenciales, datos privados, contenido de publicaciones, cuerpos ni URLs internas. REST autorizado es la única fuente de snapshots de datos.
- Requiere todos los flags de aprobación del release, apagados por defecto. Se añade CI de contrato y compilación; SemVer componente 1.2.1 → 1.3.0 y global candidato 1.13.0 sin despliegue.


## [1.2.1] - 2026-11-05

- Consolida SemVer por componente y despliegues automáticos a staging/producción por push.
- Sincroniza versión nativa y manifiesto del release global Dhole.


### Notas conservadas de master


- Actualiza versión SemVer del componente y metadatos del ecosistema Dhole 1.3.1.
- Garantiza despliegues por push en master/develop y preserva las comprobaciones CI.


## [1.2.0] - 2026-11-05

- Incorporates universal Dhole SemVer policy with GitHub Actions checks.
- Synchronizes service assembly metadata with the ecosystem version.
- Adds permanent Codex instructions and coordinated release requirements.
