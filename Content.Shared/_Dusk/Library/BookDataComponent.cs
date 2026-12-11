using Robust.Shared.GameStates;

namespace Content.Shared._Dusk.Library;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class BookDataComponent : Component
{
    [ViewVariables, AutoNetworkedField]
    public string? Id;

    [ViewVariables]
    public LibraryDatabaseEntry Entry;

    [ViewVariables, NonSerialized]
    public LibraryDatabaseComponent Database;
}
