# Progress

Work state for Bennewitz.Ninja.AgentForge, updated in the same change as the work it describes. What has stopped
changing moves out rather than piling up.

## Published

Nothing yet on nuget.org. Versions up to `2026.4.1221` exist only on ClaudeForge's GitHub Packages
feed, from before the move, and stay there.

## On `main`, not yet released

The import from ClaudeForge (its `plans/00011`, step 5):

- Generated from Bennewitz.Ninja.Templates `2026.4.1217` with `dotnet new bbpkg -n AgentForge
  --RepoOwner JanusMael`. A later template sync moves pins only, and never brings in a file the
  template gained since, so this version says what to compare against.
- Taken from JanusMael/ClaudeForge `ed691d34205e230a98ddb4b239c1cb138f7e3ba7`. Every moved file except the `.csproj` files is
  byte-identical to that commit. Earlier history stays there.
- Targets `net10.0`, not the template's `net11.0`, because ClaudeForge is on .NET 10 and a `net10.0`
  project cannot use a `net11.0` library. It moves after ClaudeForge does.

Since the import:

- `RawReferenceTests` holds that nothing under `src/` references `AgentForge.Sdk.Raw`. ClaudeForge's
  `AssemblyLayeringTests` checked that, and it did not move.
- `LazyReadOnlyList<T>` moved from `Bennewitz.Ninja.AgentForge.Sdk.Internal` to
  `Bennewitz.Ninja.AgentForge.Sdk`, before a release makes that a breaking change. ⚠ ClaudeForge's
  `HooksAccessor`, `MarketplacesAccessor`, `PermissionsAccessor` and `EnabledPluginsAccessor` change
  their `using` when it takes the package.

- On GitHub since 2026-12-30, `main` pushed as it was built.
- Each package has a `Description` written for nuget.org, naming no app, and `PackageTags`.
- The family's sections on shared lessons are in `AGENTS.md` and `src/AGENTS.md` (Templates' `plans/00017`).
  The one on tests that drive a UI is left out: no test here does. The two guides beside the code have a
  `CLAUDE.md`, so that Claude Code loads them.

### What was carried from ClaudeForge's build

| From ClaudeForge | Here |
|---|---|
| `IsTrimmable`, `EnableTrimAnalyzer` | The template's `src/Directory.Build.props` sets both |
| `src/.editorconfig`: `BNCQ1001` as a warning, off by default in the package | Carried as it is |
| `MSBuildWarningsAsErrors` `MSB9008` | The root `Directory.Build.props` |
| CodeQuality on every `src` project | On every project, tests included, as the template does |
| `BNCQ1002`, `CS1591` and `CS1573` off by project | Carried in each `.csproj` |
| AutoVersioning, `AssemblyProduct`, the PDB policy, `LangVersion` `preview` | The template's root `Directory.Build.props` has the same values |
| `UseMicrosoftTestingPlatformRunner`, `FakeTimeProvider`, the linked `MessageAssert.cs` | `tests/Directory.Build.props` |
| Inline and property versions | `Directory.Packages.props`, at ClaudeForge's versions |
| `*.zip binary` | `.gitattributes` |

### What was dropped, and why

| From ClaudeForge | Why |
|---|---|
| `IsContinuousIntegration` | `repo-conventions check` requires it unset, and nothing reads it |
| `PackageVersion` taken from `AutoPackageVersion` | The release packs the tag's version and pushes each id by that exact file name |
| `UseSharedPackages`, `SharedPackageVersion` and their targets | There is one reference mode here |
| `ExcludeNonDistributableFromPublish` | Nothing here is published as an app |
| `Microsoft.Testing.Extensions.TrxReport` | Nothing asks for a `.trx` |
| *(the template's)* `CentralPackageTransitivePinningEnabled` | Off here, decided 2026-12-24. On, three packages listed dependencies that their projects do not reference. `Directory.Packages.props` says more |
| `src/PACKAGE-README.md` | Every package carries the root `README.md` |
| `Company` set to `AssemblyCompany` | AutoVersioning writes the assembly's company from `AssemblyCompany` |

The family's analyzers that ClaudeForge does not run, `VSTHRD101` and `VSTHRD110` everywhere and
CodeQuality on the tests, find nothing, so no suppression was added.

## Next

1. `repo-conventions apply`, then `check --admin` (maintainer).
2. One trusted-publishing policy, `Bennewitz.Ninja.AgentForge.*`, and the `NUGET_USER` variable
   (maintainer). See `docs/publishing.md`.
3. The first release (maintainer). Its version must be later than `2026.4.1221`, or one version would
   exist on two feeds with different bytes. `release-target.cs` reads nuget.org only, so this is
   checked by hand.
4. ClaudeForge consumes the packages from nuget.org and removes its copy.

⚠ Until step 4 is done, `src/AgentForge.*`, `tests/AgentForge.*` and `tests/Shared/` are frozen in
ClaudeForge: a change to them is made here.

## Before the first release

- **Five persisted strings in `AgentForge.Core` name Claude on purpose**, so that old exports still
  read: `includesClaudeCode`, `includesClaudeDesktop`, `ClaudeCode` and `ClaudeDesktop` in
  `ExportManifest.cs`, and `_claudeforge_sanitization_error` in `BackupJsonContext.cs`. They are not
  to be renamed.

## Backlog

**The guides in `src/AgentForge.Sdk` and `src/AgentForge.Core/Settings` still describe ClaudeForge's tree**:
its tests, its grants and its view-models. Each says so at the top. Rewrite them for this repository.

**Typed replacements for `AgentForge.Sdk.Raw`.** Each of its members, `GetScopeValue`,
`GetEffectiveNode`, `ComputeEffectiveSnapshot`, `GetLayeredValueSnapshot`, `GetDirtyDocuments`,
`WorkspaceForGui` and `McpServer.PreservedFields`, gets a typed replacement in `AgentForge.Sdk`. When
one lands, mark the Raw member `[Obsolete]` and point it at the replacement. Raw retires once it is
empty.
