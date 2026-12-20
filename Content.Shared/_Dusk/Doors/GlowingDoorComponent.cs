namespace Content.Shared._Dusk.Doors;

/// <summary>
/// This exists to add unlit layers to a door's animations, since DoorSystem does not do that itself.
/// </summary>
[RegisterComponent]
public sealed partial class GlowingDoorComponent : Component
{

    /// <summary>
    /// Whether the door lights should be visible.
    /// </summary>
    [DataField]
    public bool OpenUnlitVisible = false;

    /// <summary>
    /// The sprite state used to animate the airlock frame when the airlock opens.
    /// </summary>
    [DataField]
    public string OpeningSpriteState = "opening_unlit";


    /// <summary>
    /// The sprite state used to animate the airlock frame when the airlock closes.
    /// </summary>
    [DataField]
    public string ClosingSpriteState = "closing_unlit";

    /// The sprite state used for the open airlock lights.
    /// </summary>
    [DataField]
    public string OpenSpriteState = "open_unlit";

    /// <summary>
    /// The sprite state used for the closed airlock lights.
    /// </summary>
    [DataField]
    public string ClosedSpriteState = "closed_unlit";

}
