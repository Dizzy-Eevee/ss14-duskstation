using Content.Server.Instruments;
using Content.Shared._Dusk.Instruments;
using Content.Shared.Popups;
using System.Linq;

namespace Content.Server._Dusk.Instruments;

public sealed class InstrumentLearnerSystem : EntitySystem
{
    [Dependency] private LyrebirdSystem _lyrebird = default!;
    [Dependency] private SharedPopupSystem _popup = default!;

    public override void Initialize()
    {
        SubscribeLocalEvent<InstrumentLearnerComponent, InstrumentLearnerDoAfterEvent>(OnDoAfter);
        SubscribeLocalEvent<InstrumentLearnerComponent, InstrumentLearnerLyrebirdDoAfterEvent>(OnLyrebirdDoAfter);
    }

    private void OnDoAfter(Entity<InstrumentLearnerComponent> ent, ref InstrumentLearnerDoAfterEvent args)
    {
        if (args.Cancelled || args.Handled)
            return;

        if (!TryComp<SwappableInstrumentComponent>(ent, out var instrument))
            return;

        foreach (var entry in args.InstrumentsToLearn)
        {
            instrument.InstrumentList.TryAdd(entry.Key, entry.Value);
        }

        _popup.PopupEntity(Loc.GetString(ent.Comp.DoAfterSuccess), ent, ent);

        args.Handled = true;
    }
    private void OnLyrebirdDoAfter(Entity<InstrumentLearnerComponent> ent, ref InstrumentLearnerLyrebirdDoAfterEvent args)
    {
        if (args.Cancelled || args.Handled)
            return;
        if (HasComp<LyrebirdComponent>(ent))
            return;
        EnsureComp<LyrebirdComponent>(ent);
        _popup.PopupEntity(Loc.GetString(ent.Comp.LyrebirdSuccess), ent, ent, PopupType.Medium);
        _lyrebird.AddImplant(ent);
        args.Handled = true;
    }
}

