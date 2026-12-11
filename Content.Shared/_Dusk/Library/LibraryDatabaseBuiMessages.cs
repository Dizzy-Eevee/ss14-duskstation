using Robust.Shared.Serialization;

namespace Content.Shared._Dusk.Library;

[Serializable, NetSerializable]
public enum LibraryDatabaseUiKey : byte
{
    Key
}

[Serializable, NetSerializable]
public sealed class LibraryDatabaseBoundInterfaceState : BoundUserInterfaceState
{
    public readonly LibraryDatabaseEntry[] Entries;
    public readonly LibraryDatabaseEntry Selected;
    public readonly string Loaner;
    public readonly TimeSpan? LoanDuration;

    public LibraryDatabaseBoundInterfaceState(LibraryDatabaseEntry[] entries, LibraryDatabaseEntry selected, string loaner, TimeSpan? loanDuration)
    {
        Entries = entries;
        Selected = selected;
        Loaner = loaner;
        LoanDuration = loanDuration;
    }
}

[Serializable, NetSerializable]
public sealed class LibraryDatabaseSetLoanMessage : BoundUserInterfaceMessage
{
    public readonly LibraryDatabaseEntry Entry;
    public readonly string Loaner;
    public readonly TimeSpan? LoanDuration;

    public LibraryDatabaseSetLoanMessage(LibraryDatabaseEntry entry, string loaner, TimeSpan? loanDuration)
    {
        Entry = entry;
        Loaner = loaner;
        LoanDuration = loanDuration;
    }
}

[Serializable, NetSerializable]
public sealed class LibraryDatabaseCancelLoanMessage : BoundUserInterfaceMessage
{
    public readonly LibraryDatabaseEntry Entry;
    public readonly string Loaner;

    public LibraryDatabaseCancelLoanMessage(LibraryDatabaseEntry entry, string loaner)
    {
        Entry = entry;
        Loaner = loaner;
    }
}

[Serializable, NetSerializable]
public sealed class LibraryDatabaseRequestMessage : BoundUserInterfaceMessage;
