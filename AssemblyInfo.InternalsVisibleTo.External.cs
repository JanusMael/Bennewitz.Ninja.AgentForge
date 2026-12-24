// AssemblyInfo.InternalsVisibleTo.External.cs: grants to assemblies OUTSIDE this repository.
//
// Written by hand. `repo-conventions grants` writes this file only when it is missing, and never
// touches it after. Directory.Build.targets links it into every project that links
// AssemblyInfo.InternalsVisibleTo.cs, so a name here sees the internals of every such project.
//
// A name is an ASSEMBLY name. A grant to the root namespace instead compiles, ships and grants
// nothing. An internal another repository uses is a promise: change it only together with a release
// of that repository. See docs/repository-conventions.md in Bennewitz.Ninja.Templates.
//
// ⛔ ClaudeForge TEST assemblies only, never a product assembly. Each drives an AgentForge seam with
// Claude's own data, which the tests here cannot hold. The allowed names are
// tests/Shared/AgentForgeExternalFriends.cs, and ExternalGrantsTests fails on any other.
//
//   ClaudeForge.Sdk.Claude.Tests: AgentForge.Core's SchemaRegistry (TryReadBundledBytesMerged,
//       OverlayFileNameFor and TestAppBaseDirOverride), over Claude's bundled schemas and overlay.
//   ClaudeForge.Tests: AgentForge.AvaloniaUI.Shell's SearchViewModel.ExecuteSearch, over Claude's
//       pinned search rows. The public surface is the debounced SearchQuery property, which a unit
//       test cannot drive through the UI dispatcher.

[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("ClaudeForge.Sdk.Claude.Tests")]
[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("ClaudeForge.Tests")]
