using Content.Shared.DoAfter;
using Content.Shared.Whitelist;
using Robust.Shared.Audio;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;
using Robust.Shared.Utility;

namespace Content.Shared._Dusk.HiddenStash;

/// <summary>
/// Allows items to be "hidden" within an entity, requiring a player to perform a verb or interact with an item in order to retrieve them.
/// </summary>
/// <remarks>
/// Hidden entity is not spawned until it is retrieved by a player. This can cause weird behavior if the entity relies heavily on server-sided logic, like mobs.
/// </remarks>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class HiddenStashComponent : Component
{
    [DataField, AutoNetworkedField]
    public List<HiddenStash> Stashes = [];
}

[DataDefinition]
[Serializable, NetSerializable]
public sealed partial class HiddenStash
{

    /// <summary>
    /// Identifier for this stash. Stashes with the same identifier will only show the examine text and verb of the earliest stash.
    /// </summary>
    /// <remarks>
    /// Stashes with the same identifier should generally have <see cref="EmptyHandSearches"/> set to the same value, and have the same <see cref="ToolWhitelist"/> and <see cref="UserRoleWhitelist"/>.
    /// If a later entry in the stash list allows searching via in-world interaction while the earlier entries must be searched via a verb, the later entry will be retrieved out of order.
    /// </remarks>
    [DataField]
    public string Identifier = "DefaultStash";

    /// <summary>
    /// If clicking with an empty hand will trigger the search.
    /// </summary>
    [DataField]
    public bool EmptyHandSearches = false;

    /// <summary>
    /// Chance that the stash will be available for searching. Range: 0-1
    /// </summary>
    [DataField]
    public float Chance = 1f;

    /// <summary>
    /// The time, in seconds, it takes to complete the search.
    /// </summary>
    [DataField]
    public float DoAfter = 5;

    /// <summary>
    /// The entity to spawn when search is completed. This will be placed in the user's hand if they have one free, on top of the searched entity if not.
    /// </summary>
    [DataField]
    public EntProtoId Reward = "Telecrystal5";

    /// <summary>
    /// Mind role whitelist for the searching player. Used to lock certain stashes to antagonists only.
    /// </summary>
    [DataField]
    public EntityWhitelist? UserRoleWhitelist;

    /// <summary>
    /// Whitelist for the tool used for searching. If null, no tool is required.
    /// </summary>
    [DataField]
    public EntityWhitelist? ToolWhitelist;

    /// <summary>
    /// Popup to display to self when beginning to search.
    /// </summary>
    [DataField]
    public LocId Popup = "hidden-stash-search-popup";

    /// <summary>
    /// Popup to display to others when beginning to search.
    /// </summary>
    [DataField]
    public LocId PopupOthers = "hidden-stash-search-popup-others";

    /// <summary>
    /// Examine text to show on unsearched stashes. Set to null for no examine.
    /// </summary>
    [DataField]
    public LocId? ExamineText = "hidden-stash-examine";

    /// <summary>
    /// Effect to spawn when search is finished. (e.g. bluespace flash)
    /// </summary>
    [DataField]
    public EntProtoId? SearchEffect;

    /// <summary>
    /// If the spawned item should visibly be picked up by the user, or "teleport" into their hand.
    /// </summary>
    [DataField]
    public bool AnimatePickup = true;

    /// <summary>
    /// Sound to play when the item is retrieved from the stash. Can be null for no sound.
    /// </summary>
    [DataField]
    public SoundSpecifier? SearchSound = new SoundCollectionSpecifier("storageRustle");

    /// <summary>
    /// Text for the context menu verb.
    /// </summary>
    [DataField]
    public LocId Verb = "hidden-stash-search";

    /// <summary>
    /// Icon for the context menu verb.
    /// </summary>
    [DataField]
    public SpriteSpecifier VerbIcon = new SpriteSpecifier.Texture(new("/Textures/Interface/VerbIcons/examine.svg.192dpi.png"));
}

[Serializable, NetSerializable]
public sealed partial class HiddenStashDoAfter : DoAfterEvent
{
    public HiddenStash Stash;
    public override DoAfterEvent Clone() => this;
}
