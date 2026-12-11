using Content.Shared.Examine;
using Content.Shared.Station;
using Robust.Shared.Network;

namespace Content.Shared._Dusk.Library;

public sealed class BookDataSystem : EntitySystem
{
    [Dependency] private INetManager _net = default!;
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<BookDataComponent, ExaminedEvent>(OnExamine);
        SubscribeLocalEvent<BookDataComponent, ComponentShutdown>(OnShutdown);
    }

    private void OnExamine(Entity<BookDataComponent> ent, ref ExaminedEvent args)
    {
        args.PushMarkup("This one's database ID is " + ent.Comp.Id);
    }
    private void OnShutdown(Entity<BookDataComponent> ent, ref ComponentShutdown args)
    {
        if (_net.IsServer)
            ent.Comp.Database.Entries.Remove(ent.Comp.Entry);
    }
}
