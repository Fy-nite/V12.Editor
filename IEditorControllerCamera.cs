namespace V12.Editor
{
    /// <summary>
    /// Optional controller-camera surface implemented by the editor viewport.
    /// <see cref="EditorControllerInput"/> toggles it, and any editor host can
    /// add its own input layer without knowing the concrete viewport service.
    /// </summary>
    public interface IEditorControllerCamera
    {
        /// <summary>When true, pad sticks drive the scene camera.</summary>
        bool Enabled { get; set; }

        /// <summary>Pad device index, or -1 for the last active pad.</summary>
        int Device { get; set; }

        /// <summary>Look rate in degrees per second at full stick deflection.</summary>
        float LookDegreesPerSecond { get; set; }

        /// <summary>Fly speed in metres per second. 0 uses the viewport's fly speed.</summary>
        float MoveSpeed { get; set; }

        /// <summary>Stick deadzone.</summary>
        float Deadzone { get; set; }
    }
}
