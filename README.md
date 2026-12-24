# Bennewitz.Ninja.AgentForge

Libraries for building apps that edit the configuration of AI coding agents. They read and write
layered JSON and JSONC settings with comments preserved, validate against JSON Schema, back up and
restore an agent's files, find its agents, commands, skills and memory files, and provide the
product-neutral half of an Avalonia desktop shell. They know about no particular agent: the
application supplies the files, scopes and schemas as descriptors.

## Packages

| Package | What it holds |
|---|---|
| `Bennewitz.Ninja.AgentForge.Abstractions` | The contracts the others share. Depends on nothing beyond the base class library |
| `Bennewitz.Ninja.AgentForge.Artifacts` | Finds agents, commands, skills, rules and memory files across an ordered list of sources, and reports which definition of a name applies |
| `Bennewitz.Ninja.AgentForge.Core` | The engines: schema loading and validation, the layered settings workspace, backup and restore, platform paths, and the update check |
| `Bennewitz.Ninja.AgentForge.Sdk` | The typed client over the engines: open a configuration, read and write it by scope, back it up, and inspect MCP servers, memory and artifacts |
| `Bennewitz.Ninja.AgentForge.Sdk.Raw` | The JSON below the typed client. See the next section before taking it |
| `Bennewitz.Ninja.AgentForge.AvaloniaUI.Shell` | View-models for an Avalonia configuration editor: navigation, search, save, backup and status |

## Install

Most applications need the SDK, and a desktop app the shell as well:

```bash
dotnet add package Bennewitz.Ninja.AgentForge.Sdk
dotnet add package Bennewitz.Ninja.AgentForge.AvaloniaUI.Shell
```

All packages target .NET 10 and are marked trimmable.

## When to use `AgentForge.Sdk.Raw`

`AgentForge.Sdk` keeps JSON types off its public surface. `AgentForge.Sdk.Raw` adds extension members
that expose them: a scope's stored JSON, the merged effective document, the documents a save would
write and their differences, the fields a typed model does not know, and the live settings workspace.

Take it to write a typed SDK for a particular agent, or to show or log exactly what is about to be
written. An application that only reads and changes settings does not need it. Its members are
expected to be replaced by typed ones in `AgentForge.Sdk`, and marked obsolete as that happens.

## Licence

MIT. See [LICENSE](https://github.com/JanusMael/Bennewitz.Ninja.AgentForge/blob/main/LICENSE).
