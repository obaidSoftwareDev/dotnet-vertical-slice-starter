# Test and acceptance plan

## Starter
- `dotnet build` must pass with zero warnings and errors.
- Apply the committed migration to an empty development database.
- Run the HTTP smoke script against a dedicated disposable test database only.
- Install the template and generate a differently named solution; build it and repeat the smoke checks.
- Do not run the write tests against business or shared production data.

## Project-specific acceptance matrix
| ID | Scenario | Expected | Actual / evidence | Status |
|---|---|---|---|---|
| EX-001 | Valid task creation | 201 + saved record | [record observed result] | Not run |
| EX-002 | Reuse stale update version | 409; data unchanged | [evidence] | Not run |
| PRJ-001 | [scenario] | [expected] | [evidence] | Not run |

Record dates, commit, exact command, environment and failures. Test permissions and migration upgrades explicitly once your application implements them.
