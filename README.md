# V12.Editor

Editor interaction for V12.

This package is the math layered on top of a dumb viewport:

- a camera ray is built from the viewport camera and the mouse position
- `SceneQuery` returns the engine element the ray hits
- the editor turns that hit into selection, gizmo drag, or orbit input
- hotkeys come from the engine input/action system

It does not render, does not own a backend, and does not belong in the engine
assembly. A game never needs this package.

## Relationship to the other repos

| Repo | Role |
|---|---|
| `V12-Engine` | World, ECS, rendering and UI contracts |
| `V12.Basic` | Gameplay components and systems |
| `V12.Paper` | Prowl Paper/Origami/Quill UI implementation |
| `V12.Editor` (this repo) | Editor viewport math, picking, gizmos |
| `Nova` / `V12.Monogame` | Backend renderers |
| `V12Studio` | Authoring tool and host |

## Building

```powershell
dotnet build
```

Inside `V12-Monorepo` the local props shim imports the monorepo paths. For a
standalone checkout, place `V12-Engine` at `libs/V12` or pass:

```powershell
dotnet build -p:V12EngineProject="..\V12-Engine\V12.csproj"
```
