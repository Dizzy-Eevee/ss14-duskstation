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
    public ProtoId<ToolQualityPrototype> Quality = "Prying";

    [DataField]
    public float DoAfter = 7;

    [DataField]
    public LocId PryVerb = "verb-force-lock";

    [DataField]
    public LocId PryBlockedMessage = "simple-tool-usage-blocked-message";

    [DataField]
    public SoundSpecifier PrySound = new SoundCollectionSpecifier("MetalBreak");

    [DataField]
    public LocId BrokenLockExamine = "examine-text-lock-tampered";

    [DataField]
    public bool PryingBreaksLock = false;

    [ViewVariables]
    public bool LockBroken = false;

    [ViewVariables]
    public bool LockDamaged = false;
    [ViewVariables]
    public LocId BrokenLockAttemptPopup = "lock-broken-popup";
}

[Serializable, NetSerializable]
public sealed partial class PryLockDoAfterEvent : SimpleDoAfterEvent;
