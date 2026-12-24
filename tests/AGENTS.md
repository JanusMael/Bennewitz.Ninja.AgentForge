# AGENTS.md — `tests/`

The test projects. `tests/Directory.Build.props` makes every project here an xUnit v3 test
executable that is never packed.

| Project | What it covers |
|---|---|
| `AgentForge.Tests` | Packaging: the package lists, the trimmable mark, the external grants and who references `AgentForge.Sdk.Raw` |
| `AgentForge.Artifacts.Tests` | Resolution order |
| `AgentForge.Core.Tests` | The engines, and restoring the frozen backup archives |
| `AgentForge.Sdk.Tests` | The typed client |
| `AgentForge.AvaloniaUI.Shell.Tests` | The shell's view-models, and under `Architecture/` the guards over all six shipped assemblies |

`Shared/` holds files linked into several projects. `NeutralTestProduct.cs` is an agent that is not a
real one, so no test here needs a real product's data.

## Rules

| Rule | Why | Guarded by |
|---|---|---|
| Tests run on Microsoft.Testing.Platform | `dotnet test` takes `--solution` and rejects VSTest-only switches | `global.json`, `test.runner` |
| `tests/Directory.Build.props` imports the root props explicitly | Without it, every test project silently loses the root's target framework and nullable settings | the import line itself |
| The tests under `Packaging/` stay as strong as they are | They are the only thing standing between a packaging mistake and a permanent release | `PackagingTests`, `TrimmableTests` |
| The six shipped assemblies pass AssemblyQuality's BNAQ1001 to BNAQ1006, each skipping nothing and inspecting something. BNAQ1002 runs on `AgentForge.Sdk` alone: the others carry JSON types on purpose | A consumer binds against the compiled shape, which a source analyser does not see | `Architecture/AssemblyQualityTests`, in `AgentForge.AvaloniaUI.Shell.Tests` |

⛔ **Never weaken a packaging test to make it pass.** `PackagingTests` reads the project files and
both package lists; `TrimmableTests` reads the trimmable mark off the compiled assembly. When one
fails, the package list or the project is wrong, not the test.
