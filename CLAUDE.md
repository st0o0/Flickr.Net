# Flickr.Net

## Documentation

Anvil (https://anvil.st0o0.net) is binding for all C# in this repository. It is a requirement, not background reading.

- Index of pages: https://anvil.st0o0.net/llms.txt (full text: https://anvil.st0o0.net/llms-full.txt)
- Look conventions and library docs up with the `snotra` MCP tools (`search_docs`, `read_page`, `list_pages`) before fetching URLs; the sources are listed in `.snotra.json`.
- Read the matching Anvil page before writing or changing code in an area. If the `anvil` Claude Code plugin is installed it hands the page over on the first edit per topic; otherwise read it yourself.
- When delegating C# work to a subagent, state in the prompt that Anvil is binding.

Rules further down in this file override Anvil where they conflict.

## Hard rules

These rules are binding and repeat the most-violated parts of Anvil. They are not the whole of Anvil: read the matching page (snotra `read_page`) before working in an area.

### Always

- Every new enum starts with `Unknown = 0`; every member of a persistence enum has an explicit `int` value that is never changed, reused or reordered.
- Convert between enum types only with an exhaustive `switch` expression whose `_ => throw new ArgumentOutOfRangeException(...)` arm covers `Unknown`; never `(Target)(int)source`.
- Never use `string` for a value from a known finite set and never call `.ToString()` on an enum in a response.
- Never modify `.editorconfig` (no custom style or naming rules, no severity changes), add `<NoWarn>` or `#pragma warning disable`; fix the code. The build stays at 0 warnings; run `dotnet format` after editing `.cs` files.
- Add and remove packages only with `dotnet add package` / `dotnet remove package`, never by editing `.csproj` or `Directory.Packages.props` by hand.
- No `async void`, `.Result` or `.Wait()`; pass a `CancellationToken` through wherever the signature allows one; inject `TimeProvider`, never read `DateTime.Now` / `DateTime.UtcNow`.
- Tests assert the exact value (never only "not null" or "did not throw"), never use `Thread.Sleep` / `Task.Delay`, and pass `TestContext.Current.CancellationToken`.

Details: `/csharp/coding-standards/`, `/csharp/async-patterns/`, `/csharp/type-design/`, `/csharp/enum-conventions/`, `/testing/philosophy/`, `/testing/assertions/`, `/getting-started/project-scaffolding/`.

## Project

.NET client library (NuGet `Flickr.Net`) for the Flickr API: OAuth 1.0a, `IHttpClientFactory` integration, DI via `AddFlickr(...)`, optional `HybridCache` via `AddFlickrCaching()`. Also usable without DI (`new FlickrClient(key, secret)`). Apache-2.0. See `README.md` and `MIGRATION.md`.

## Solution structure (`src/Flickr.Net.slnx`)

- `Flickr.Net` — the library (net10.0). Folders: `Configuration`, `Entities`, `Enums`, `Exceptions`, `Extensions`, `Flickrs` (API areas), `Internals`, `SearchOptions`, `Settings`. Entry point: `ServiceCollectionExtensions.cs`. Internals are visible to both test projects.
- `Flickr.Net.Test` — unit tests (xUnit v3 on Microsoft.Testing.Platform, NSubstitute)
- `Flickr.Net.IntegrationTest` — integration tests against a local WireMock server (`Fixtures/WireMockFixture.cs`); no credentials needed

## Build & test

```bash
dotnet build src/Flickr.Net.slnx
cd src && dotnet test --project Flickr.Net.Test
```

## Quality gates

Slopwatch runs via Claude Code hook (`.claude/settings.json`, baseline in `.slopwatch/`).
Manual strict run from the repo root: `dotnet slopwatch analyze -d . --fail-on warning`.

- Never disable tests (`Skip=`, `Ignore`, `#if false`)
- Never suppress warnings (`#pragma warning disable`, `SuppressMessage`, `<NoWarn>`)
- Never add empty catch blocks
- Never add `Task.Delay` / `Thread.Sleep` in tests
- Never bypass CPM with inline `Version` attributes

Fix the underlying issue instead; don't touch the baseline without documented justification.

## Project conventions

- Central Package Management — versions in `src/Directory.Packages.props`
- `TreatWarningsAsErrors` is on; `.editorconfig` defines style — don't modify it to silence warnings
- The library project uses `packages.lock.json` (locked restore) — commit lock file changes when dependencies change
- The public API of `Flickr.Net` is pinned by `Microsoft.CodeAnalysis.PublicApiAnalyzers` (`src/Flickr.Net/PublicAPI.Shipped.txt` / `PublicAPI.Unshipped.txt`)
- A new public member goes into `PublicAPI.Unshipped.txt` (IDE code fix or `dotnet format analyzers --diagnostics RS0016`)
- Removing or changing a shipped member is a breaking change: needs a `*REMOVED*` entry and a `feat!`/`fix!` commit
- At release the unshipped entries move to `PublicAPI.Shipped.txt`
- Spec-driven changes use OpenSpec (`openspec/`, `/opsx` commands and `openspec-*` skills)
- Releases via release-please; Conventional Commits enforced by commitlint
- Single-line commit messages, no body
