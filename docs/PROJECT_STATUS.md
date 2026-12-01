# SlotEngine — Project Status

> Última actualización: 2026-12-01 (hora local America/Monterrey)
> Estado: Sprint 0 técnicamente completado
> Fuente de verdad del código: repositorio GitHub `Pacomsoft/slotengine`
> Fotografía confirmada tras integrar PR #22; verificar GitHub al retomar.

## 1. Resumen ejecutivo

SlotEngine es una plataforma SaaS multi-tenant y white-label para negocios de servicios.

Stack acordado:
- Frontend: Next.js 16, React, TypeScript, Tailwind CSS y shadcn/ui.
- Backend: ASP.NET Core Web API .NET 10 y OpenAPI.
- Persistencia: PostgreSQL 17 y EF Core 10.0.15 (fundación integrada).
- Infraestructura local: Docker Compose con PostgreSQL 17.
- CI/CD: GitHub Actions (CI del frontend y backend operativos).

Se completaron el frontend, la API inicial, PostgreSQL local, las convenciones de configuración por ambiente y una primera integración entre frontend y backend mediante `GET /health`. La conectividad EF Core/PostgreSQL y las migraciones baseline están verificadas; no existen autenticación ni aislamiento multi-tenant implementados.

## 2. Estado confirmado de Git

Repositorio: https://github.com/Pacomsoft/slotengine

Último commit confirmado de `main` al cierre:
`af1e98f` — Persistence Foundation (#22)

Estado local reportado por el usuario:
- Rama: `main`.
- Sincronizada con `origin/main` mediante `git pull --ff-only`.
- Working tree limpio tras integrar PR #22 y eliminar la rama de trabajo.

Este estado local corresponde al cierre reportado; volver a verificar antes de la próxima tarea.

## 3. Trabajo completado

| ID | Entregable | Evidencia |
| --- | --- | --- |
| SLOT-001 | Herramientas locales verificadas | Git, Node.js, npm, .NET SDK y Docker |
| SLOT-002 | Repositorio y documentación inicial | Commit `04bb306` |
| SLOT-003 | Frontend Next.js inicializado | PR #1, merge `05ef53f` |
| SLOT-010 | shadcn/ui, Button y pantalla de prueba | PR #2, merge `5c5b94d` |
| SLOT-011 | CI del frontend con GitHub Actions | PR #3, merge `831d78b` |
| SLOT-012 | Documentación de continuidad | PR #4, merge `8034236` |
| SLOT-004 | ASP.NET Core Web API .NET 10 y OpenAPI | PR #5, merge `8caae70` |
| SLOT-005 | PostgreSQL 17 con Docker Compose y volumen persistente | PR #7, merge `5d0390e` |
| SLOT-006 | Plantillas y convenciones de configuración por ambiente | PR #8, merge `f9508f5` |
| SLOT-007 | Health check de API y visualización desde Next.js | PR #9, merge `d3e9f0b` |

| SLOT-008 | Backend CI, xUnit y política de SDK | PR #11 (`8fade66`), PR #12 (`b423b52`) |

Validaciones conocidas:
- Backend CI PR #12: SDK efectivo 10.0.404, restore/build/test en Release exitosos, 0 warnings y 0 errores, 2 pruebas aprobadas. Run: https://github.com/Pacomsoft/slotengine/actions/runs/45921659467
- Auditoría local NuGet directa y transitiva sin vulnerabilidades conocidas según fuentes consultadas.
- `global.json`: 10.0.404, latestFeature, allowPrerelease=false; workflow instala desde el archivo y verifica la versión mediante Bash.
- Pendiente: verificar la rama negativa del script si se requiere, y planificar protección de ramas.
- Frontend: `npm run lint` y `npm run build` exitosos durante SLOT-006; Frontend CI del PR #9 exitoso (run 45310094901).
- Backend: `dotnet build SlotEngine.slnx` exitoso con el workaround de workloads documentado.
- API: `GET /api/v1` y `GET /health` verificados localmente; `GET /health` devolvió HTTP 200 / `Healthy`.
- PostgreSQL: `docker compose config --quiet`, contenedor `healthy`, consulta SQL y persistencia tras reiniciar el contenedor verificadas localmente.
- Integración web/API: se mostraron los estados `Disponible` y `No Disponible` según disponibilidad de la API; se agregó `Suspense` por requerimientos de `cacheComponents`.
- La implementación de health checks actual es básica y no verifica PostgreSQL.

## Refinamiento metodológico (2026-11-27)

PR #13 (`bca50d1`) y #14 (`fb44bed`) integrados, confirmados mediante GitHub. Roadmap de aprendizaje y protocolo de evaluación disponibles en `docs/learning/`. Dirección hexagonal propuesta en esa sesión; aprobada el 2026-11-28, implementación pendiente. No se modificó runtime en los ejercicios de esta sesión. Branch cleanup reportado: 12 ramas locales y 15 remotas eliminadas, main intacta. Verificación individual previa incompleta; no afirmar ausencia de commits únicos en todas las ramas. Perfil de competencias privado.

## 4. Pendientes del Sprint 0

- SLOT-009: completado mediante PR #16.

SLOT-008 completado técnicamente; ambos pipelines operativos. Sprint 0: 12 de 12 tareas integradas.

## 5. Próximo incremento

**Siguiente: SLOT-016 — Identity Foundation.**

Objetivo: definir el patrón de sesión y establecer identidad interna con Google OIDC; continuar según ROADMAP.

Pendientes técnicos conocidos:
- La incidencia histórica de workloads no bloqueó build/test con SDK 10.0.404; reparación integral de workloads no verificada.
- Revisar la advertencia de redirección HTTPS al usar la API solo sobre HTTP local.
- Verificar persistencia de entidades, restricciones y atomicidad en incrementos funcionales.
- La URL de API usada por la web depende de `SLOTENGINE_API_URL`; al probar localmente deben coincidir sus puertos con los de la API.

## 6. Decisiones y convenciones vigentes

- Monorepo y monolito modular como arquitectura inicial.
- `main` como rama principal; ramas cortas por tarea.
- Conventional Commits, Pull Requests revisados y Squash and merge como estrategia habitual.
- Configuración y secretos locales fuera de Git; versionar únicamente plantillas sin credenciales.
- En Next.js, el estado de la API se consulta desde un Server Component, con timeout, manejo de error y `Suspense` para la petición dinámica.
- Un endpoint `/health` básico no prueba el estado de toda la infraestructura.
- No declarar tareas terminadas sin evidencia ni inventar implementaciones.

## 7. Protocolo de reanudación

Al comenzar una nueva sesión:
1. Consultar `instrucciones.md`.
2. Leer este archivo, `docs/ROADMAP.md` y `docs/ENGINEERING_LOG.md`.
3. Verificar los últimos commits y PRs integrados en GitHub.
4. Contrastar documentación y repositorio; informar discrepancias.
5. Confirmar el estado local de Git antes de crear una rama de trabajo.
6. Retomar SLOT-016 sin repetir tareas ya completadas.

Prioridad ante contradicciones:
- Código integrado: GitHub y Git.
- Decisiones y metodología: instrucciones rectoras y documentación.
- Plan vigente: este archivo y ROADMAP contrastados con GitHub.

## 8. Regla de cierre de sesión

Al terminar un incremento:
- Confirmar integraciones en `main`.
- Actualizar este documento, ENGINEERING_LOG y ROADMAP con evidencias.
- Identificar pendientes, riesgos y siguiente incremento.
- Indicar si los archivos adjuntos a ChatGPT requieren sincronización.

La documentación no reemplaza la verificación del repositorio.

## Cierre técnico Sprint 0 — 2026-11-27
SLOT-009 integrado en PR #16 (`f33aa63`); clonación local independiente, PostgreSQL aislado healthy, SDK 10.0.404, Node 24.14.0, npm ci, lint/build y backend Release 2/2 pruebas. API /health, /api/v1 y OpenAPI verificados; Next.js eligió 3007 por conflicto de puerto. La captura no identifica URL. npm audit y --omit=dev: 4 hallazgos moderados en cadena shadcn → ts-morph → @ts-morph/common → minimatch (GHSA-g3hv-75wg-m249); remediación pendiente en ese cierre histórico; resuelta en SLOT-013 el 2026-11-28. HTTPS y protección de ramas pendientes. No se verificó CI específico de PR #16 ni instalación en otra máquina.
Próximo en ese cierre histórico: revisión de dependencias y diseño; completados en sesión del 2026-11-28, hosting pendiente. Diagnóstico inicial distribuido en prácticas breves.

## Cierre 2026-11-28
- SLOT-013 integrado: PR #18, `a5c017b`; Frontend CI exitoso (run 46197044865). npm audit fix y npm audit fix --omit=dev reportaron 0; npm ci restauró dependencias de desarrollo y reportó 0; lint/build y smoke visual local exitosos. Solo package-lock.json cambió. No se verificó explotabilidad previa ni regresión integral.
- Sprint 0 permanece 12/12. HU-001 refinada, no implementada. Aprobados Slug + ID, onboarding progresivo, hexagonal progresiva, shared database/schema y Google OIDC inicial. ADR-001 y ADR-006 documentan decisiones; ADR-002 pendiente de patrón de sesión. No existe todavía EF Core, autenticación real ni aislamiento tenant.
- Pendientes: ESLint 9.39.5 deprecated, HTTPS, protección de ramas, workloads, hosting, confirmación de rotación de posible credencial; contrato HU-001 (país, límites, ID, idempotencia), permisos y pruebas. No exponer públicamente sin controles.

## Cierre 2026-11-30
SLOT-014 integrado mediante PR #20 (`90cd0b9`), commit original `0e4dead`. Cinco archivos, +43 líneas; cuatro proyectos backend y un proyecto de integración, net10.0. Referencias directas: API → Application, Infrastructure; Infrastructure → Application; Application → Domain; Domain → ninguna; IntegrationTests → API. Backend CI [46546831791](https://github.com/Pacomsoft/slotengine/actions/runs/46546831791): SDK 10.0.404, cinco proyectos Release, 0 warnings/errores, 2/2 pruebas (/health y /api/v1). Local restore/build/test exitosos; auditoría NuGet sin hallazgos conocidos según fuentes consultadas, inventario efectivo del núcleo sin filtro pendiente. No se implementaron entidades, puertos, DI funcional, EF Core ni autenticación. Main local sincronizada y limpia; diff vacío antes de borrar rama local tras squash, PR integrado confirmado por agente. Próximo: SLOT-015.

## Cierre 2026-12-01
SLOT-015 integrado mediante [PR #22](https://github.com/Pacomsoft/slotengine/pull/22), `af1e98f` (commits originales `aa275e5`, `9cb32b6`; 13 archivos, +222/-3). EF Core/Relational/Design y CLI 10.0.15, proveedor Npgsql EF 10.0.3, PostgreSQL 17. DbContext vacío en Infrastructure, DI Scoped, validación de cadena ausente/vacía y User Secrets en API. Domain y Application sin paquetes directos ni transitivos; Application solo referencia Domain. Restore/build Release, 6/6 tests locales y [Backend CI 46745316259](https://github.com/Pacomsoft/slotengine/actions/runs/46745316259) exitosos (SDK 10.0.404, 0 warnings/errores). Fábrica Testing con configuración sintética; pruebas HTTP sin PostgreSQL local accesible. Auditoría NuGet sin vulnerabilidades conocidas según fuentes consultadas. InitialBaseline `20261201200825_InitialBaseline`: SQL revisado, aplicación, repetición sin cambios, rollback a 0 y reaplicación confirmados en PostgreSQL; historial 1→1→0→1, tabla auxiliar infrastructure_check conservada. Modelo sin cambios pendientes. Main local sincronizada y limpia, diff vacío antes de eliminar rama tras squash. No se verificó persistencia de entidades, restricciones ni atomicidad de negocio; validar en SLOT-017/018. SEC-02: rotación de credencial de desarrollo pendiente, riesgo local temporalmente aceptado; no se detectaron credenciales reales en el diff y .env está ignorado/no rastreado actualmente. Próximo: SLOT-016, definir patrón de sesión Google OIDC antes de implementar.
