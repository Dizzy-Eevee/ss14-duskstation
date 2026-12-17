namespace Content.Server._Dusk.Instruments;

[RegisterComponent]
public sealed partial class InstrumentLearnerComponent : Component
{
    [DataField]
    public float Delay = 2f;
    [DataField]
    public LocId VerbText = "instrument-learner-verb";
    [DataField]
    public LocId DoAfterStart = "instrument-learner-start-popup";
    [DataField]
    public LocId DoAfterSuccess = "instrument-learner-success-popup";
    [DataField]
    public LocId LyrebirdSuccess = "instrument-learner-lyrebird-success-popup";

}
