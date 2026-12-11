using Robust.Shared.Audio;
using Robust.Shared.GameStates;

namespace Content.Shared._Dusk.Library;

[RegisterComponent]
public sealed partial class LibraryDatabaseScannerComponent : Component
{
    [DataField]
    public SoundSpecifier DenySound = new SoundPathSpecifier(path: "/Audio/Machines/buzz-sigh.ogg");

    [DataField]
    public SoundSpecifier SuccessSound = new SoundPathSpecifier(path: "/Audio/Effects/Cargo/ping.ogg");

    [DataField]
    public LibraryDatabaseComponent? LinkedDatabase;
}
