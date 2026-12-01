# SlotEngine — Architecture Overview

> Estado: arquitectura objetivo v0.1 · Actualización: 2026-12-01 (fundación de persistencia integrada)

## 1. Principios
- Empezar con **monolito modular**, no microservicios.
- Separar lógica de negocio, persistencia, API y UI.
- Aislamiento multiempresa desde el primer endpoint de datos de negocio.
- Seguridad y observabilidad por diseño.
- Automatizar pruebas y despliegues progresivamente.
- Evitar introducir componentes no justificados por una necesidad real.

## 2. Stack base (por validar al inicializar)
| Capa | Tecnología | Responsabilidad |
| --- | --- | --- |
| Web | Next.js, React, TypeScript | Panel, onboarding y portal público |
| Backend | ASP.NET Core Web API, C# | API, autorización, reglas de negocio |
| Persistencia | PostgreSQL y Entity Framework Core | Entidades, consultas y migraciones |
| Local | Docker Compose | Base de datos y servicios de apoyo |
| Repositorio | Git + GitHub | Historial, PR, issues |
| Automatización | GitHub Actions | Build, lint, tests y CI/CD |
| Identidad | Google OpenID Connect + sesiones seguras | Inicio de sesión y identidad |
| Pagos | Mercado Pago sandbox (primero) | Checkout, webhooks y conciliación |

Se verifican versiones, SDK, licencias y compatibilidad al iniciar el proyecto.

## 3. Diagrama lógico
```mermaid
flowchart TD
    U[Owners, Staff y Clientes] --> W[Next.js Web]
    W --> A[ASP.NET Core API]
    A --> I[Identidad y permisos]
    A --> B[Empresas y configuración]
    A --> S[Servicios y agenda]
    A --> F[Cobros y finanzas]
    I --> DB[(PostgreSQL)]
    B --> DB
    S --> DB
    F --> DB
    I --> G[Google OIDC]
    F --> P[Proveedor de pagos]
    P --> H[Endpoint de webhooks]
    H --> F
```

## 4. Multi-tenancy
**Modelo inicial aceptado ([ADR-001](adr/0001-multi-tenancy-strategy.md)):** base de datos compartida y esquema compartido, con `BusinessId` en entidades de negocio y verificación de permisos por membresía.

- El tenant se resuelve a partir del negocio seleccionado/ruta **y se valida contra la sesión y membresías**.
- No confiar en un `BusinessId` enviado por el frontend sin autorización.
- Aplicar filtros de tenant y restricciones también a operaciones de escritura, agregaciones y consultas raw SQL.
- Revisar claves únicas compuestas por tenant cuando sea necesario.
- Las rutas públicas solo exponen datos permitidos por las reglas de publicación.
- Crear pruebas de aislamiento cruzado para cada endpoint relevante.
- Considerar PostgreSQL Row-Level Security como defensa adicional, sujeto a diseño de conexión y pruebas; no reemplaza validaciones de autorización.

## 5. Identidad y roles
- Google OIDC para identidad; la cuenta de plataforma tiene identificador interno independiente del email.
- `Users` almacena identidad interna; `BusinessMemberships` relaciona usuario, empresa y rol.
- `PlatformAdmin` es rol global separado de `Owner` y `Staff`, que son roles por empresa.
- Controlar sesiones, tokens, expiración, CSRF y cookies de acuerdo con el flujo elegido.
- Privilegios mínimos, trazabilidad de acciones administrativas y acceso de soporte excepcional.

## 6. Módulos lógicos iniciales
- **Identity:** usuarios, autenticación y sesiones.
- **Businesses:** registro, configuración, branding y membresías.
- **Catalog:** servicios y precios.
- **Scheduling:** disponibilidad, recursos y citas.
- **CRM:** clientes e historial.
- **Billing:** cobros, reembolsos y pasarelas.
- **Finance:** costos, gastos, reportes de contribución.
- **Platform:** administración SaaS y auditoría.

Los límites se reflejarán en namespaces/carpetas y evolucionarán según necesidades reales.

## 7. Entidades iniciales
`User`, `Business`, `BusinessMembership`, `BusinessSettings`, `Service`, `Customer`, `Appointment`, `Payment`, `Expense`, `AuditLog`.

Se agregarán `Employee`, `Resource`, `AvailabilityRule`, `PaymentProviderConnection`, `Subscription` y otras cuando las historias de usuario lo requieran. No crear tablas especulativas en la primera migración.

## 8. Pagos
Distinguir claramente:
1. **Cobro por uso de SlotEngine:** empresa → plataforma.
2. **Cobro del servicio:** cliente final → empresa.

Iniciar con registro manual de cobros; integrar después Mercado Pago en ambiente de pruebas. Para pagos reales, verificar modelo marketplace, requisitos por país y cuenta conectada. Nunca almacenar PAN/CVV.

Para toda integración:
- Mantener credenciales solo en backend y secret stores.
- Verificar autenticidad de webhooks.
- Implementar idempotencia, deduplicación y reintentos seguros.
- Consultar estado del pago al proveedor para conciliación.
- Registrar eventos y errores sin datos sensibles.

## 9. Estrategia Git y estructura propuesta
```text
slotengine/
  apps/
    web/                  # Next.js
  src/
    SlotEngine.Api/       # ASP.NET Core
    SlotEngine.Domain/    # Entidades e invariantes
    SlotEngine.Application/ # Casos de uso y puertos
    SlotEngine.Infrastructure/  # Persistencia e integraciones
  tests/
  docs/
    adr/
  .github/workflows/
  compose.yaml
  README.md
  PRODUCT.md
  ARCHITECTURE.md
  ROADMAP.md
  CONTRIBUTING.md
```
La estructura es una guía; las carpetas y proyectos concretos se ajustarán durante Sprint 0.

## 10. Ambientes y despliegue
- `local`: desarrollo con variables y credenciales locales ignoradas por Git.
- `staging`: integración y pruebas con datos sintéticos.
- `production`: usuarios reales, secretos administrados, backups y monitoreo.

CI mínima: formato/lint, compilación, pruebas y análisis de dependencias cuando corresponda. CD: despliegues automatizados con controles apropiados por ambiente, migraciones gestionadas y rollback documentado.

## 11. Calidad y seguridad
- Validaciones en backend; el frontend solo complementa la experiencia.
- Tests unitarios, integración con DB y pruebas end-to-end de flujos críticos.
- Logs estructurados con correlation ID; sin secretos ni PII sensible.
- Manejo homogéneo de errores, health checks y métricas básicas.
- Revisiones de permisos, rate limits y controles antiabuso en endpoints públicos.
- Backups y restauración probada antes de producción.

## 12. Registro de ADR
- [ADR-001](adr/0001-multi-tenancy-strategy.md): tenancy aceptado, no implementado.
- ADR-002: Google OIDC inicial aprobado; patrón de autenticación y sesiones pendiente.
- ADR-003: hosting y persistencia por ambiente.
- ADR-004: estrategia de reservas concurrentes.
- ADR-005: licencia de distribución.

- [ADR-006](adr/0006-hexagonal-architecture.md): arquitectura hexagonal progresiva aceptada; estructura integrada en SLOT-014.

## 13. Dirección hexagonal y entrega
Domain contiene reglas; Application coordina casos de uso y define puertos necesarios; Infrastructure implementa adaptadores de salida; API/Presentation adapta entradas. Las dependencias del núcleo no apuntan a frameworks externos. El host compone adaptadores; no crear proyectos o interfaces sin necesidad. Entregar vertical slices con tareas habilitadoras. Google es el primer proveedor, no el único posible: identidad interna independiente, vinculación segura futura sin asociación automática por email. Microsoft, Apple y credenciales propias quedan fuera del incremento inicial. Identidades simuladas solo en pruebas, nunca bypass de producción.

## 14. Estructura .NET integrada — SLOT-014
PR #20: API → Application, Infrastructure; Infrastructure → Application; Application → Domain; Domain sin referencias a proyectos; IntegrationTests → API. Las referencias son directas; las transitivas también importan. El núcleo continúa sin lógica de negocio; el host es la raíz de composición desde SLOT-015.

## 15. Persistencia integrada — SLOT-015
PR #22 (`af1e98f`): EF Core 10.0.15, Npgsql EF 10.0.3, PostgreSQL 17. `SlotEngineDbContext` y migraciones en `Infrastructure/Persistence`; API registra `AddInfrastructure(builder.Configuration)` antes de Build. DbContext Scoped; cadena `ConnectionStrings:SlotEngine` obligatoria, secretos locales fuera de Git. EF Design privado en API, CLI local versionada. Domain/Application sin dependencias NuGet directas/transitivas. Migraciones explícitas con Infrastructure como proyecto destino y API como startup; no se aplican automáticamente al arrancar. InitialBaseline vacía, historial verificado al aplicar/revertir/reaplicar. Fábrica de pruebas configura host Testing con cadena sintética; no conecta a PostgreSQL. `/health` sigue siendo liveness, no readiness de DB. No hay entidades ni repositorios de negocio; restricciones y transacciones reales pendientes. No cambia ADR-001/006 ni decide patrón de sesión ADR-002.
