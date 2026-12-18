using Content.Server._Dusk.Instruments; // Dusk Change: Harpy instrument leaner system
using Content.Shared._Dusk.Instruments; // Dusk Change: Harpy instrument leaner system
using Content.Shared.DoAfter; // Dusk Change: Harpy instrument leaner system
using Content.Shared.Instruments;
using Content.Shared.Mobs.Components; // Dusk Change: Harpy instrument leaner system
using Content.Shared.Popups;
using Content.Shared.Verbs;
using Robust.Shared.Player;
using System.Linq; // Dusk Change: Harpy instrument leaner system

namespace Content.Server.Instruments;

public sealed class SwappableInstrumentSystem : EntitySystem
{
    [Dependency] private readonly SharedInstrumentSystem _sharedInstrument = default!;
    [Dependency] private readonly SharedPopupSystem _popup = default!;
    [Dependency] private SharedDoAfterSystem _doAfterSystem = default!; // Dusk Change: Harpy instrument learner system

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<SwappableInstrumentComponent, GetVerbsEvent<AlternativeVerb>>(AddStyleVerb);
    }

    private void AddStyleVerb(EntityUid uid, SwappableInstrumentComponent component, GetVerbsEvent<AlternativeVerb> args)
    {
        if (!args.CanInteract || !args.CanAccess || component.InstrumentList.Count <= 1)
            return;

        if (!TryComp<InstrumentComponent>(uid, out var instrument))
            return;

        // Start Dusk Change: Disallows other entities from changing a harpy's instrument
        if (component.OnlySetBySelf && uid != args.User) // Frontier: restrict instrument changes
            return; // Frontier: restrict instrument changes
        // End Dusk Change

        var priority = 0;
        foreach (var entry in component.InstrumentList)
        {
            AlternativeVerb selection = new()
            {
                Text = entry.Key,
                Category = VerbCategory.InstrumentStyle,
                Priority = priority,
                Act = () =>
                {
                    _sharedInstrument.SetInstrumentProgram(uid, instrument, entry.Value.Item1, entry.Value.Item2);
                    _popup.PopupEntity(Loc.GetString("swappable-instrument-component-style-set", ("style", entry.Key)),
                        args.User, args.User);
                }
            };

            priority--;
            args.Verbs.Add(selection);
        }

        // Start Dusk Change: Harpy instrument leaner system
        if (TryComp<InstrumentLearnerComponent>(args.User, out var learner) &&
            TryComp<SwappableInstrumentComponent>(args.User, out var userInstrument) &&
            !HasComp<MobStateComponent>(uid)) // Funny as it would be, harpies learning from other harpies causes issues.
        {
            if (!TryComp(uid, out MetaDataComponent? metadata))
                return;

            var targetList = userInstrument.InstrumentList.Values.ToList();
            var toLearn = new Dictionary<string, (byte, byte)>();

            foreach (var entry in component.InstrumentList)
            {
                if (!targetList.Contains(entry.Value))
                {
                    toLearn.Add(Loc.GetString("instrument-learner-label-format", ("instrument", metadata.EntityName), ("style", entry.Key)), entry.Value);
                }
            }

            if (toLearn.Count == 0)
                return;

            var user = args.User;

            AlternativeVerb learn = new()
            {
                Text = Loc.GetString(learner.VerbText),
                Priority = 1,
                Act = () =>
                {
                    var ev = new InstrumentLearnerDoAfterEvent() { InstrumentsToLearn = toLearn };
                    if (_doAfterSystem.TryStartDoAfter(new DoAfterArgs(EntityManager, user, learner.Delay, ev, user)
                    {
                        BreakOnMove = true,
                        BreakOnWeightlessMove = true,
                        BreakOnDamage = true,
                        CancelDuplicate = true
                    }))
                        _popup.PopupEntity(Loc.GetString(learner.DoAfterStart), user, user);
                }
            };
            args.Verbs.Add(learn);
        }
        // End Dusk Change
    }
}
