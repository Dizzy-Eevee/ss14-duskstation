using Robust.Shared.GameStates;

namespace Content.Shared._Dusk.Library;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class BookDataComponent : Component
{
    [DataField, AutoNetworkedField]
    public string Id;
}
