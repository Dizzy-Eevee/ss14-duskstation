namespace Content.Server._Dusk.Instruments;

/// <summary>
/// Allows the entity to add soundfonts to their instrument list by interacting with instruments.
/// Requires both InstrumentComponent and SwappableInstrumentComponent.
/// </summary>
[RegisterComponent]
public sealed partial class InstrumentLearnerComponent : Component
{
    /// <summary>
    /// The length of the learning doAfter
    /// </summary>
    [DataField]
    public float Delay = 2f;

    /// <summary>
    /// The text to display in the context menu of the instrument.
    /// </summary>
    [DataField]
    public LocId VerbText = "instrument-learner-verb";

    /// <summary>
    /// The text to display when the learning doAfter starts.
    /// </summary>
    [DataField]
    public LocId DoAfterStart = "instrument-learner-start-popup";

    /// <summary>
    /// The text to display when the learning doAfter completes successfully.
    /// </summary>
    [DataField]
    public LocId DoAfterSuccess = "instrument-learner-success-popup";

    /// <summary>
    /// The text to display when LyrebirdComponent is added to the entity.
    /// This will be displayed in a larger size than the other popups.
    /// </summary>
    [DataField]
    public LocId LyrebirdSuccess = "instrument-learner-lyrebird-success-popup";

}
