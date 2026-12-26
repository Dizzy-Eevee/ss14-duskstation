using Content.Shared.DoAfter;
using Content.Shared.Tools;
using Robust.Shared.Audio;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._Dusk.Lock;

/// <summary>
/// Allows a lock to be forced open, damaged (optionally beyond usability), and subsequently repaired through tool usage.
/// </summary>
[RegisterComponent]
public sealed partial class PryableLockComponent : Component
{
    /// <summary>
    /// The tool quality required to force the lock open.
    /// </summary>
    [DataField]
    public ProtoId<ToolQualityPrototype> PryQuality = "Prying";

    /// <summary>
    /// Time, in seconds, it takes to force the lock open.
    /// </summary>
    [DataField]
    public float PryDoAfter = 7;

    /// <summary>
    /// The text for the lock-forcing verb in the context menu.
    /// </summary>
    [DataField]
    public LocId PryVerb = "verb-force-lock";

    /// <summary>
    /// The text to show when the lock-forcing verb is clicked without the appropriate tool.
    /// </summary>
    [DataField]
    public LocId PryBlockedMessage = "simple-tool-usage-blocked-message";

    /// <summary>
    /// The fuel requirement to force the lock open, if the tool used is a welder.
    /// </summary>
    [DataField]
    public float PryFuelCost = 10;

    /// <summary>
    /// The sound to play when the lock is forced open.
    /// </summary>
    [DataField]
    public SoundSpecifier PrySound = new SoundCollectionSpecifier("MetalBreak");

    /// <summary>
    /// If forcing the lock open should break it and prevent it from being lockable.
    /// </summary>
    [DataField]
    public bool PryingBreaksLock = false;

    /// <summary>
    /// If the lock can be repaired once broken.
    /// </summary>
    [DataField]
    public bool CanRepair = true;

    /// <summary>
    /// If repairing the lock should remove all evidence of damage.
    /// </summary>
    [DataField]
    public bool RepairingFixesDamage = false;

    /// <summary>
    /// The tool quality needed to repair a broken lock.
    /// </summary>
    [DataField]
    public ProtoId<ToolQualityPrototype> RepairQuality = "Welding";

    /// <summary>
    /// The time, in seconds, required to repair the lock.
    /// </summary>
    [DataField]
    public float RepairDoAfter = 10;

    /// <summary>
    /// The text for the lock repair verb in the context menu.
    /// </summary>
    [DataField]
    public LocId RepairVerb = "verb-repair-lock";

    /// <summary>
    /// The text to show when the lock repairing verb is clicked without the appropriate tool.
    /// </summary>
    [DataField]
    public LocId RepairBlockedMessage = "simple-tool-usage-blocked-message";

    /// <summary>
    /// The fuel requirement to repair the lock, if the tool used is a welder.
    /// </summary>
    [DataField]
    public float RepairFuelCost = 10;

    /// <summary>
    /// The popup to show when the lock is successfully repaired.
    /// </summary>
    [DataField]
    public LocId RepairFinishedPopup = "lock-repair-popup";

    /// <summary>
    /// Examine text to indicate that the lock has been tampered with.
    /// If <see cref="RepairingFixesDamage"/> is false, this will persist even after the lock is repaired.
    /// </summary>
    [DataField]
    public LocId DamagedLockExamine = "examine-text-lock-tampered";

    /// <summary>
    /// Examine text to indicate that the lock has been broken.
    /// </summary>
    [DataField]
    public LocId BrokenLockExamine = "examine-text-lock-broken";

    /// <summary>
    /// The popup to show when attempting to toggle a broken lock.
    /// </summary>
    [DataField]
    public LocId BrokenLockAttemptPopup = "lock-broken-popup";

    [ViewVariables]
    public bool LockBroken = false;

    [ViewVariables]
    public bool LockDamaged = false;

}

[Serializable, NetSerializable]
public sealed partial class PryLockDoAfterEvent : SimpleDoAfterEvent;

[Serializable, NetSerializable]
public sealed partial class RepairLockDoAfterEvent : SimpleDoAfterEvent;
