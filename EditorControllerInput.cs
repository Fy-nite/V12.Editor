using System;
using System.Collections.Generic;
using V12.Core;
using V12.Core.Core.Interfaces;
using V12.Core.Diagnostics;
using V12.Core.Input;

namespace V12.Editor
{
    /// <summary>
    /// Controller-first editor input for any host that uses V12.Editor.
    ///
    /// This owns the small set of editor-wide gestures that are not the radial
    /// menu's job: toggle the analog camera, cycle the gizmo mode, and raise the
    /// common action requests. The host wires those events to its own commands
    /// and can pause the router while a modal menu is open.
    ///
    /// Pad state is read per device through <see cref="InputService"/>, so two
    /// controllers do not overwrite one another.
    /// </summary>
    public sealed class EditorControllerInput : IGameService
    {
        private readonly InputService _input;
        private readonly IEditorControllerCamera _camera;
        private readonly HashSet<(int Device, GamepadButton Button)> _previousButtons = new();

        public EditorControllerInput(
            GameRoot root,
            InputService input,
            IEditorControllerCamera camera)
        {
            _ = root;
            _input = input ?? throw new ArgumentNullException(nameof(input));
            _camera = camera ?? throw new ArgumentNullException(nameof(camera));
        }

        /// <summary>Last pad that produced input, or -1.</summary>
        public int ActiveDevice { get; private set; } = -1;

        /// <summary>Open a radial menu or other controller modal; the router
        /// suppresses its own edges while this returns true.</summary>
        public Func<bool>? IsMenuOpen { get; set; }

        public GamepadButton ToggleCameraButton { get; set; } = GamepadButton.LeftStick;
        public GamepadButton CycleGizmoButton { get; set; } = GamepadButton.Y;
        public GamepadButton CancelButton { get; set; } = GamepadButton.B;
        public GamepadButton FrameButton { get; set; } = GamepadButton.X;
        public GamepadButton DuplicateButton { get; set; } = GamepadButton.Misc1;

        public bool CameraMode => _camera.Enabled;
        public GizmoMode GizmoMode { get; private set; } = GizmoMode.Translate;

        public event Action<bool>? CameraModeChanged;
        public event Action<GizmoMode>? GizmoModeChanged;
        public event Action? FrameRequested;
        public event Action? DuplicateRequested;

        public void Initialize(GameRoot gameRoot) { }

        /// <summary>Toggle the analog camera from a menu or a host binding.</summary>
        public void ToggleCameraMode() => SetCameraMode(!_camera.Enabled);

        public void Update(float deltaTime) { }

        public void Update(GameRoot gameRoot)
        {
            using var _zone = V12Profiler.BeginZone("Editor.Controller.Update", V12Profiler.Colors.Editor);

            var pads = _input.GetPadStates();
            if (pads.Count == 0)
            {
                if (_camera.Enabled)
                    SetCameraMode(false);
                TrackButtons(pads);
                return;
            }

            PadInputState? pad = null;
            int active = _input.LastPadDevice;
            if (active >= 0)
            {
                foreach (var candidate in pads)
                {
                    if (candidate.Device != active) continue;
                    pad = candidate;
                    break;
                }
            }

            if (pad == null)
                pad = pads[0];

            ActiveDevice = pad.Device;
            _camera.Device = pad.Device;

            // A focused Paper text field owns the keyboard. Do not let Y/X/Back
            // fire editor actions while the user is typing.
            if (_input.UiCapturesKeyboard)
            {
                TrackButtons(pads);
                return;
            }

            bool menuOpen = IsMenuOpen?.Invoke() == true;
            if (!menuOpen)
            {
                if (Pressed(pad, ToggleCameraButton))
                    SetCameraMode(!_camera.Enabled);

                if (Pressed(pad, CancelButton) && _camera.Enabled)
                    SetCameraMode(false);

                if (Pressed(pad, CycleGizmoButton))
                    SetGizmoMode(NextMode(GizmoMode));

                if (Pressed(pad, FrameButton))
                    FrameRequested?.Invoke();

                if (Pressed(pad, DuplicateButton))
                    DuplicateRequested?.Invoke();
            }

            TrackButtons(pads);
        }

        private void SetCameraMode(bool enabled)
        {
            if (_camera.Enabled == enabled)
                return;

            _camera.Enabled = enabled;
            CameraModeChanged?.Invoke(enabled);
        }

        private void SetGizmoMode(GizmoMode mode)
        {
            if (GizmoMode == mode)
                return;

            GizmoMode = mode;
            GizmoModeChanged?.Invoke(mode);
        }

        private bool Pressed(PadInputState pad, GamepadButton button)
            => pad.IsDown(button) && !_previousButtons.Contains((pad.Device, button));

        private void TrackButtons(IReadOnlyList<PadInputState> pads)
        {
            _previousButtons.Clear();
            foreach (var pad in pads)
            {
                foreach (var button in pad.Buttons)
                    _previousButtons.Add((pad.Device, button));
            }
        }

        private static GizmoMode NextMode(GizmoMode mode) => mode switch
        {
            GizmoMode.Translate => GizmoMode.Rotate,
            GizmoMode.Rotate => GizmoMode.Scale,
            _ => GizmoMode.Translate,
        };
    }
}
