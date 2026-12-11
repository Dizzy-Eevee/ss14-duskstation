using Content.Shared.Station;

namespace Content.Shared._Dusk.Library;

public sealed partial class LibraryDatabaseSystem : EntitySystem
{
    [Dependency] private SharedStationSystem _station = default!;
    public override void Initialize()
    {
        SubscribeLocalEvent<LibraryDatabaseComponent, MapInitEvent>(OnMapInit);
    }

    private void OnMapInit(Entity<LibraryDatabaseComponent> ent, ref MapInitEvent args)
    {
        var station = _station.GetOwningStation(ent);
        if (!station.HasValue)
            return;

        EnsureComp<LibraryDatabaseComponent>(station.Value);
    }
}
