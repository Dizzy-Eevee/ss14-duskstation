using Content.Shared.DoAfter;
using Content.Shared.Whitelist;
using Robust.Shared.Audio;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;
using Robust.Shared.Utility;

namespace Content.Shared._Dusk.HiddenStash;

/// <summary>
/// Spawns an item when a player uses a verb on the entity.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class HiddenStashComponent : Component
{
    /// <summary>
    /// The time, in seconds, it takes to complete the search.
    /// </summary>
    [DataField, AutoNetworkedField]
    public float DoAfter = 5;

    /// <summary>
    /// The entity to spawn when search is completed. This will be placed in the user's hand if they have one free, on top of the searched entity if not.
    /// </summary>
    [DataField, AutoNetworkedField]
    public EntProtoId Reward = "Telecrystal5";

    /// <summary>
    /// Mind role whitelist for the searching player. Used to lock certain stashes to antagonists only.
    /// </summary>
    [DataField, AutoNetworkedField]
    public EntityWhitelist? UserRoleWhitelist;

    /// <summary>
    /// Whitelist for the tool used for searching. If null, no tool is required.
    /// </summary>
    [DataField, AutoNetworkedField]
    public EntityWhitelist? ToolWhitelist;

    /// <summary>
    /// Popup to display to self when beginning to search.
    /// </summary>
    [DataField, AutoNetworkedField]
    public LocId Popup = "hidden-stash-search-popup";

    /// <summary>
    /// Popup to display to others when beginning to search.
    /// </summary>
    [DataField, AutoNetworkedField]
    public LocId PopupOthers = "hidden-stash-search-popup-others";

    /// <summary>
    /// Examine text to show on unsearched stashes. Set to null for no examine.
    /// </summary>
    [DataField, AutoNetworkedField]
    public LocId? ExamineText = "hidden-stash-examine";

    /// <summary>
    /// Effect to spawn when search is finished. (e.g. bluespace flash)
    /// </summary>
    [DataField, AutoNetworkedField]
    public EntProtoId? SearchEffect;

    /// <summary>
    /// If the spawned item should visibly be picked up by the user, or "teleport" into their hand.
    /// </summary>
    [DataField, AutoNetworkedField]
    public bool AnimatePickup = true;

    /// <summary>
    /// Sound to play when the item is retrieved from the stash. Can be null for no sound.
    /// </summary>
    [DataField, AutoNetworkedField]
    public SoundSpecifier? SearchSound = new SoundCollectionSpecifier("storageRustle");

    /// <summary>
    /// Text for the context menu verb.
    /// </summary>
    [DataField, AutoNetworkedField]
    public LocId Verb = "hidden-stash-search";

    /// <summary>
    /// Icon for the context menu verb.
    /// </summary>
    [DataField]
    public SpriteSpecifier VerbIcon = new SpriteSpecifier.Texture(new("/Textures/Interface/VerbIcons/examine.svg.192dpi.png"));

    /// <summary>
    /// If true, this stash can only be searched once, ever.
    /// </summary>
    [DataField, AutoNetworkedField]
    public bool OnlyOnceGlobal = true;

    /// <summary>
    /// If true, this stash can only be searched once per entity.
    /// </summary>
    /// <remarks>
    /// Checks the physical entity, not the mind, so that searching a repeatable stash as one entity doesn't block you from doing so as another (e.g. ghost roles)
    /// </remarks>
    [DataField, AutoNetworkedField]
    public bool OnlyOncePerUser = true;

    [ViewVariables, AutoNetworkedField]
    public bool Searched = false;

    [ViewVariables, AutoNetworkedField]
    public HashSet<EntityUid> SearchedBy = [];
}

[Serializable, NetSerializable]
public sealed partial class HiddenStashDoAfter : SimpleDoAfterEvent;
