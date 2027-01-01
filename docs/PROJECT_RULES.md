# Project engineering rules

> Starter defaults. Adapt the bracketed placeholders to your own project before release. Changes to these rules should be reviewed by the owner.

## 1. Scope and workflow
- Read PROJECT-CONTEXT.md, the relevant requirement, existing feature, and applicable ADR before changing code.
- Keep unrelated work out of the change. Preserve existing behaviour unless the requirement explicitly changes it.
- Use a dedicated branch and small reviewable commits. Do not merge or deploy without the owner's agreed process.
- Record actual changes and check results in TIMELINE.md; distinguish implemented, tested, and deployed.
- If a requirement is unclear or needs a business decision, record it as a question, not an assumption.

## 2. Architecture
- Organize by use case: each command/query owns its request, handler, validation, and endpoint where applicable.
- Commands mutate state; queries read without tracking. Pass CancellationToken through all I/O.
- Share infrastructure and stable contracts only; avoid generic repositories or service layers unless a use case actually needs them.
- Keep endpoint transport concerns separate from business logic. Use explicit registration rather than opaque scanning.
- Document important tradeoffs in an ADR, including alternatives and what would trigger revisiting the decision.

## 3. API and data
- Return meaningful status codes and Problem Details; validate input before side effects.
- Pagination is bounded and deterministically ordered; do not expose raw exceptions or sensitive internal IDs unnecessarily.
- Use database constraints and transactions for invariants; define concurrency/idempotency where duplicate writes matter.
- Apply migrations explicitly, never reset databases to fix an upgrade. Plan backup/recovery before production schema changes.
- Configuration comes from environment/secret storage; no credentials in source, logs, screenshots, test fixtures or documentation.
- Treat all external data as untrusted. Add authentication and resource-level authorization before publishing business routes.

## 4. Quality and release
- Build with warnings treated as errors; add tests covering happy paths, validation, failures, access and concurrency where applicable.
- Verify the generated template using a different project name. Exercise the actual API with an isolated test database.
- Never claim a test passed without evidence. State exact commands, outcomes, and untested scope.
- Update requirements, API contracts, and onboarding instructions in the same changeset.
- Keep code readable, avoid premature abstractions, and prefer simple names. Do not add packages without a clear need.

## 5. Project-specific rules (replace)
- Owner/approver: [team or person]
- Release and approval policy: [e.g., PR review + CI checks]
- Tenant or branch access policy: [define explicitly]
- Business invariants and audit policy: [define explicitly]
- UI/accessibility and integration standards: [define explicitly]
