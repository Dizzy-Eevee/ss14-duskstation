using Robust.Shared.Serialization;

namespace Content.Shared._Dusk.Library;

[RegisterComponent]
public sealed partial class LibraryDatabaseComponent : Component
{
    [ViewVariables]
    public List<LibraryDatabaseEntry> Entries = [];
}

[Serializable, NetSerializable]
public struct LibraryDatabaseEntry
{
    [ViewVariables]
    public NetEntity Book;
    [ViewVariables]
    public string ID;
    [ViewVariables]
    public string Name;
    [ViewVariables]
    public string Loaner;
    [ViewVariables]
    public TimeSpan? LoanTimestamp;
    [ViewVariables]
    public TimeSpan? LoanDuration;
}

[ByRefEvent]
public record struct LibraryDatabaseAddEvent(LibraryDatabaseEntry Entry);

[ByRefEvent]
public record struct LibraryDatabaseRemoveEvent(LibraryDatabaseEntry Entry);

[ByRefEvent]
public record struct LibraryDatabaseLoanedEvent(LibraryDatabaseEntry Entry);

[ByRefEvent]
public record struct LibraryDatabaseLoanExpiryEvent(LibraryDatabaseEntry Entry);
