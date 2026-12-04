# DholeContentService 2.0.0 — email signatures only

The only active business API is `/api/content/email-signatures`, protected by existing content.signatures.view/create/edit/delete scopes. The legacy CMS, media, campaigns, forms, meetings, publishing and preview endpoints and background tasks are no longer mounted. Health and authenticated infrastructure route inventory remain.

Signature data is persisted in PostgreSQL `content.email_signatures`. Only the name is mandatory; contacts are optional, and revision is required for mutation. Audit and minimal list invalidations are committed through the existing transactional Outbox. The fixed audience is content:signature-list:00000000-0000-4000-8000-000000000066. Do not enable realtime release flags independently of approved ecosystem rollout.

Old PostgreSQL tables, migrations and dormant code remain deliberately intact until a verified backup and dependency audit support irreversible cleanup. The migration is additive; rollback is an application rollback, never DROP of historical data. Pangolin uses its own CMS backend in source; production routing must be verified before promotion.
The old cms.* permissions are retired. Auth migrates equivalent existing CRUD grants; refresh the session after deployment. Realtime access uses the same signature view permission.
