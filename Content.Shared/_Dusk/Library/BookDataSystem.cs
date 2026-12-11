using Content.Shared.Examine;

namespace Content.Shared._Dusk.Library;

public sealed class BookDataSystem : EntitySystem
{

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<BookDataComponent, ExaminedEvent>(OnExamine);
    }

    private void OnExamine(Entity<BookDataComponent> ent, ref ExaminedEvent args)
    {
        args.PushMarkup("This one's database ID is " + ent.Comp.Id);
    }
}
