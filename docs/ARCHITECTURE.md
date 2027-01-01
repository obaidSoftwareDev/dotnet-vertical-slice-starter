# Architecture

## Current sample
A modular, single ASP.NET Core host with one database and feature-local commands/queries. Not microservices and not full enterprise infrastructure.

```mermaid
flowchart LR
  C[HTTP client] --> E[Task endpoint]
  E --> V[Validation / HTTP errors]
  V --> H[Command or query handler]
  H --> DB[(PostgreSQL)]
  H --> E
  E --> C
```

Each Task use case is a complete slice under Features/Tasks. The domain entity and response model are shared within the feature; DbContext and health/validation utilities are infrastructure. Update and delete require a version token and use EF optimistic concurrency. Read queries use AsNoTracking and pagination. The local demo is intentionally not authenticated; production routes require your own security design.

## Replace for your system
- Scope / bounded contexts: [describe]
- Integration boundaries and contracts: [describe]
- Deployment and environments: [describe]
- Data classification and ownership: [describe]
- Authentication / authorization: [describe]
- Failure and recovery strategy: [describe]
