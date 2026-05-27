# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

```bash
# Build everything
dotnet build vl-feature-flags.slnx

# Run all unit + integration + system tests (skip Playwright)
dotnet test --filter "FullyQualifiedName!~AcceptanceTests"

# Run Playwright acceptance tests (requires npm run build first)
dotnet test tests/VL.FeatureFlags.ManagementUI.AcceptanceTests/

# Run a single test project
dotnet test tests/VL.FeatureFlags.Domain.UnitTests/

# Run a single test by name filter
dotnet test --filter "FullyQualifiedName~FeatureFlagTests"

# Run tests with verbose output
dotnet test --logger "console;verbosity=normal"

# Run the API locally (in-memory or JSON file, configure appsettings.json)
dotnet run --project src/VL.FeatureFlags.Api/

# Run the Management UI (serves SPA + API on same origin)
dotnet run --project src/VL.FeatureFlags.ManagementUI/

# Build the Vue.js SPA (outputs to src/VL.FeatureFlags.ManagementUI/wwwroot/)
cd src/VL.FeatureFlags.ManagementUI/ClientApp && npm install && npm run build

# Dev server with hot-reload (proxy /api → localhost:5250)
cd src/VL.FeatureFlags.ManagementUI/ClientApp && npm run dev

# Format code
dotnet format vl-feature-flags.slnx
```

## Solution layout

```
src/
  VL.FeatureFlags.Domain/          Domain layer — entities, value objects, interfaces, ABCs
  VL.FeatureFlags.Application/     Application layer — evaluation & command services, DI wiring
  VL.FeatureFlags.Infrastructure/  Infrastructure layer — evaluator, repositories, hashing
  VL.FeatureFlags.Api/             ASP.NET Core REST API (thin shell over the application layer)
  VL.FeatureFlags.ManagementUI/    ASP.NET Core + Vue.js SPA management plane
    ClientApp/                     Vite 6 + Vue 3 + Vuetify 3 + Pinia + Vue Router 4
tests/
  VL.FeatureFlags.Domain.UnitTests/                     Pure unit tests (no I/O)
  VL.FeatureFlags.Application.UnitTests/                Unit tests with hand-written test doubles
  VL.FeatureFlags.Infrastructure.IntegrationTests/      Real evaluator, hash provider, file I/O
  VL.FeatureFlags.Api.SystemTests/                      HTTP-level tests via WebApplicationFactory
  VL.FeatureFlags.ManagementUI.AcceptanceTests/         Playwright browser tests against real Kestrel
```

## Architecture

### Domain layer (`VL.FeatureFlags.Domain`)

All domain types are framework-free. The key abstractions:

- **`FeatureFlag`** (aggregate root) — owns an ordered `IReadOnlyList<TargetingRule>`. Rules are always kept sorted by `Priority` ascending; the first match wins at evaluation time.
- **`TargetingRule`** (entity) — pairs a `RuleCondition` (data-only) with a `FlagValue` return value.
- **`RuleCondition`** (abstract VO) — two concrete types:
  - `AttributeCondition` — attribute name + `AttributeOperator` + comparison value
  - `PercentageRolloutCondition` — percentage in [0, 100]
- **`FlagValue`** (discriminated-union VO) — wraps `bool` or `string`; use `FromBool`/`FromString` factories and `AsBool`/`AsString` accessors.
- **`UserContext`** — userId (nullable for anonymous) + case-insensitive attribute dictionary.
- **`EvaluationResult`** — resolved value + `EvaluationReason` + optional matched-rule description.

Every major component follows the **Interface + Abstract Base** pattern:
`IFeatureFlagEvaluator` → `FeatureFlagEvaluatorBase` → `DefaultFeatureFlagEvaluator`  
`IFeatureFlagRepository` → `FeatureFlagRepositoryBase` → `InMemoryFeatureFlagRepository` / `JsonFileFeatureFlagRepository`  
`IRuleConditionEvaluator` → `RuleConditionEvaluatorBase` → `AttributeRuleConditionEvaluator` / `PercentageRolloutConditionEvaluator`  
`IHashProvider` → `HashProviderBase` → `Sha256HashProvider`

### Evaluation pipeline (`Infrastructure.Evaluation`)

`DefaultFeatureFlagEvaluator` extends `FeatureFlagEvaluatorBase` (which handles the disabled-flag and default-value short-circuits) and injects a list of `IRuleConditionEvaluator` strategies. For each rule the evaluator calls `CanEvaluate` on each strategy, then dispatches to the matching one.

### Percentage-rollout stability

`Sha256HashProvider` computes `SHA256(userId:flagKey)`, reads the first 4 bytes as a big-endian `uint`, and takes `% 100`. Same inputs → same bucket, deterministically, even across process restarts. Anonymous users (`UserId == null`) always receive `false` for percentage rules.

### Persistence

- **`InMemoryFeatureFlagRepository`** — `ConcurrentDictionary`, suitable for tests, embedded use, and Lambda cold-start seeding. Can be pre-seeded via the constructor.
- **`JsonFileFeatureFlagRepository`** — reads/writes a JSON file with a `SemaphoreSlim` writer lock and atomic rename (`flags.json.tmp` → `flags.json`). Configured via `JsonFileRepositoryOptions` (section `FeatureFlags:JsonFile` in `appsettings.json`, or configure in code).

### Dependency Injection

**In-memory** (tests, embedded, Lambda):
```csharp
services.AddFeatureFlagApplication();
services.AddFeatureFlagInfrastructureInMemory();
```

**JSON file** (single-node server, Lambda with mounted config):
```csharp
services.AddFeatureFlagApplication();
services.AddFeatureFlagInfrastructureJsonFile(opts => opts.FilePath = "/etc/flags/flags.json");
```

### REST API (`VL.FeatureFlags.Api`)

| Method | Route | Description |
|--------|-------|-------------|
| `POST` | `/api/flags/{name}/evaluate` | Evaluate a flag. Body: `{userId, attributes}`. Always 200 — unknown flags return `{reason:"FlagNotFound", value:false}`. |
| `GET` | `/api/flags` | List all flags |
| `GET` | `/api/flags/{key}` | Get a single flag |
| `POST` | `/api/flags` | Create a flag |
| `POST` | `/api/flags/{key}/rules` | Add a targeting rule |
| `DELETE` | `/api/flags/{key}/rules/{ruleId}` | Remove a rule |
| `POST` | `/api/flags/{key}/enable` | Enable a flag |
| `POST` | `/api/flags/{key}/disable` | Disable a flag |
| `DELETE` | `/api/flags/{key}` | Delete a flag |

### Adding a new condition type

1. Add a new sealed class in `Domain/ValueObjects/` extending `RuleCondition`.
2. Add a new evaluator in `Infrastructure/Evaluation/` extending `RuleConditionEvaluatorBase`.
3. Register the evaluator with DI in `Infrastructure/DependencyInjection/ServiceCollectionExtensions.cs`.
4. Extend `FlagMapper` and `ConditionRecord` in `Infrastructure/Serialization/` for JSON persistence.

### Adding a new repository backend

1. Create a class extending `FeatureFlagRepositoryBase` (implements the 4 abstract methods; `ExistsAsync` has a default implementation).
2. Add a DI extension method in `Infrastructure/DependencyInjection/`.

### Management UI (`VL.FeatureFlags.ManagementUI`)

The ManagementUI project **reuses all REST controllers** from `VL.FeatureFlags.Api` via `AddApplicationPart(typeof(EvaluationController).Assembly)`. It does NOT run `VL.FeatureFlags.Api`'s `Program.cs` — it only borrows the controller classes.

The Vue.js SPA (`ClientApp/`) is built to `wwwroot/` and served by `UseStaticFiles()` + `MapFallbackToFile("index.html")`. In development, Vite runs on port 5173 and proxies `/api` → `http://localhost:5250` (the .NET host). In production, both the SPA and API are served from the same origin.

**Storage mode** is controlled by `FeatureFlags:StorageMode` in `appsettings.json`: `"InMemory"` (default) or `"JsonFile"`.

**Important known gotcha**: `key` is a reserved special attribute in Vue 3 and cannot be used as a component prop name. The flag-detail route uses a props function `route => ({ flagKey: route.params.key })` to remap the `:key` route param to the `flagKey` prop in `FlagDetailView.vue`.

**Enum serialization**: The API is configured with `JsonStringEnumConverter`, so `AddRuleRequest.Operator` accepts both string names (`"Equals"`) and integer values (`0`).

### Acceptance tests (`VL.FeatureFlags.ManagementUI.AcceptanceTests`)

Tests spin up a real Kestrel server (random port, in-memory storage) via `TestServerFixture : IAsyncLifetime`. Playwright's Chromium is auto-installed on first run (idempotent). The server is shared across all tests in the `AcceptanceTests` xUnit collection (sequential execution). The wwwroot must be built (`npm run build`) before running acceptance tests — `TestServerFixture` throws a descriptive error if it is missing.

**Vuetify text field filling**: In tests, use `.Locator("input")` to reach the `<input>` inside a Vuetify `v-text-field` wrapper:
```csharp
await Page.GetByTestId("input-flag-key").Locator("input").FillAsync("my-flag");
```
