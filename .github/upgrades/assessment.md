# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NET 9.0.

## Table of Contents

- [Projects Relationship Graph](#projects-relationship-graph)
- [Project Details](#project-details)

  - [src\Client\SketchQuest.Client.csproj](#srcclientsketchquestclientcsproj)
- [Aggregate NuGet packages details](#aggregate-nuget-packages-details)


## Projects Relationship Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart LR
    P1["<b>📦&nbsp;SketchQuest.Client.csproj</b><br/><small>net8.0</small>"]
    click P1 "#srcclientsketchquestclientcsproj"

```

## Project Details

<a id="srcclientsketchquestclientcsproj"></a>
### src\Client\SketchQuest.Client.csproj

#### Project Info

- **Current Target Framework:** net8.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** AspNetCore
- **Dependencies**: 0
- **Dependants**: 0
- **Number of Files**: 26
- **Lines of Code**: 11

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["SketchQuest.Client.csproj"]
        MAIN["<b>📦&nbsp;SketchQuest.Client.csproj</b><br/><small>net8.0</small>"]
        click MAIN "#srcclientsketchquestclientcsproj"
    end

```

#### Project Package References

| Package | Type | Current Version | Suggested Version | Description |
| :--- | :---: | :---: | :---: | :--- |
| Microsoft.AspNetCore.Components.WebAssembly | Explicit | 8.0.0 | 10.0.0 | NuGet package upgrade is recommended |
| Microsoft.AspNetCore.Components.WebAssembly.DevServer | Explicit | 8.0.0 | 10.0.0 | NuGet package upgrade is recommended |

## Aggregate NuGet packages details

| Package | Current Version | Suggested Version | Projects | Description |
| :--- | :---: | :---: | :--- | :--- |
| Microsoft.AspNetCore.Components.WebAssembly | 8.0.0 | 10.0.0 | [SketchQuest.Client.csproj](#sketchquestclientcsproj) | NuGet package upgrade is recommended |
| Microsoft.AspNetCore.Components.WebAssembly.DevServer | 8.0.0 | 10.0.0 | [SketchQuest.Client.csproj](#sketchquestclientcsproj) | NuGet package upgrade is recommended |

