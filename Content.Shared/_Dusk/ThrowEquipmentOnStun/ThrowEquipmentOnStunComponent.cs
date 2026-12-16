namespace Content.Shared._Dusk.ThrowEquipmentOnStun;

/// <summary>
/// Causes a piece of equipment to be unequipped and thrown when an entity is stunned (including slipping).
/// If moving, item will be thrown a specified number of tiles in the direction the entity is facing.
/// If not moving, item will be thrown 1 tile in a random direction.
/// </summary>
[RegisterComponent]
public sealed partial class ThrowEquipmentOnStunComponent : Component
{
    /// <summary>
    /// The equipment slot to target.
    /// </summary>
    [DataField]
    public string Slot = "eyes";

    /// <summary>
    /// How far, in tiles, the item should be thrown if the user was moving.
    /// </summary>
    [DataField]
    public float ThrowDistance = 3f;

    /// <summary>
    /// How much of the wearer's velocity the thrown item should inherit if the user was moving.
    /// (This is mostly a visual effect.)
    /// </summary>
    [DataField]
    public float VelocityMultiplier = 3f;

    /// <summary>
    /// How many degrees in either direction the throw can vary by.
    /// </summary>
    [DataField]
    public float AngleVariance = 30f;
}
