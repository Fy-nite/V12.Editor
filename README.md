# V12.Editor

Editor interaction for V12.

This package is the math layered on top of a dumb viewport:

- a camera ray is built from the viewport camera and the mouse position
- `SceneQuery` returns the engine element the ray hits
- the editor turns that hit into selection, gizmo drag, or orbit input
- hotkeys come from the engine input/action system
- the gizmo tree is stamped with the scene (editor-camera) view's id via
  `RenderFilterComponent.ViewId` and sized from that camera only, so a
  side-by-side game view never draws it and its scale never follows the
  wrong camera

It does not render, does not own a backend, and does not belong in the engine
assembly. A game never needs this package.

## Controller input

- `InputActionMap` in `V12-Engine` now binds pad buttons and axes per device.
- `EditorControllerInput` owns the editor-wide pad gestures: click the left
  stick to toggle the analog camera, press `Y` to cycle the gizmo mode, and
  `X` to frame the selection. It raises requests for host menus to handle the
  rest.
- `IEditorControllerCamera` is implemented by `ViewportInteractionService`, so
  any editor host can feed the same analog camera without synthesising mouse
  events. `EditorControllerInput.ToggleCameraMode()` lets a radial menu or
  toolbar drive the same switch.
- The router reads `InputService.GetPadStates()`, so a host with two pads can
  select one device instead of merging both sticks.
- The reusable radial menu itself lives in `V12.Basic.UI`, not here, so games
  can use the same wheel with their own items.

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
