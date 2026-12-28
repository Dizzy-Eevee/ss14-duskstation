using Robust.Shared.GameStates;
using Robust.Shared.Utility;

namespace Content.Shared._Dusk.Medical.SuitSensors;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class CrewMonitorSpriteOverrideComponent : Component
{
    [DataField(required: true), AutoNetworkedField]
    public ResPath Sprite;
}
