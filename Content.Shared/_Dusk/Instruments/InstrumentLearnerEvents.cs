using Content.Shared.DoAfter;
using Robust.Shared.Serialization;

namespace Content.Shared._Dusk.Instruments;

[Serializable, NetSerializable]
public sealed partial class InstrumentLearnerDoAfterEvent : DoAfterEvent
{
    public Dictionary<string, (byte, byte)> InstrumentsToLearn = [];
    public override InstrumentLearnerDoAfterEvent Clone() => this;
}

[Serializable, NetSerializable]
public sealed partial class InstrumentLearnerLyrebirdDoAfterEvent : SimpleDoAfterEvent;
