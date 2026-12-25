using Content.Shared.DoAfter;
using Content.Shared.Tools;
using Robust.Shared.Audio;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._Dusk.PryableLock;

[RegisterComponent]
public sealed partial class PryableLockComponent : Component
{

    [DataField]
    public ProtoId<ToolQualityPrototype> PryQuality = "Prying";

    [DataField]
    public float PryDoAfter = 7;

    [DataField]
    public LocId PryVerb = "verb-force-lock";

    [DataField]
    public LocId PryBlockedMessage = "simple-tool-usage-blocked-message";

    [DataField]
    public float PryFuelCost = 10;

    [DataField]
    public SoundSpecifier PrySound = new SoundCollectionSpecifier("MetalBreak");

    [DataField]
    public bool PryingBreaksLock = false;

    [DataField]
    public bool CanRepair = true;

    [DataField]
    public ProtoId<ToolQualityPrototype> RepairQuality = "Welding";

    [DataField]
    public float RepairDoAfter = 10;
    [DataField]
    public LocId RepairVerb = "verb-repair-lock";

    [DataField]
    public LocId RepairBlockedMessage = "simple-tool-usage-blocked-message";

    [DataField]
    public float RepairFuelCost = 10;

    [DataField]
    public LocId RepairFinishedPopup = "lock-repair-popup";

    [DataField]
    public LocId BrokenLockExamine = "examine-text-lock-tampered";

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
