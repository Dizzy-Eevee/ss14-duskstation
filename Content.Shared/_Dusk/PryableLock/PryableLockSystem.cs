using Content.Shared.DoAfter;
using Content.Shared.Examine;
using Content.Shared.Interaction;
using Content.Shared.Lock;
using Content.Shared.Popups;
using Content.Shared.Tools.Systems;
using Content.Shared.Verbs;
using Robust.Shared.Audio.Systems;

namespace Content.Shared._Dusk.PryableLock;

public sealed partial class PryableLockSystem : EntitySystem
{
    [Dependency] private SharedToolSystem _tools = default!;
    [Dependency] private SharedDoAfterSystem _doAfter = default!;
    [Dependency] private LockSystem _lock = default!;
    [Dependency] private SharedAudioSystem _audio = default!;
    [Dependency] private SharedPopupSystem _popup = default!;
    public override void Initialize()
    {
        SubscribeLocalEvent<PryableLockComponent, AfterInteractUsingEvent>(OnAfterInteractUsing);
        SubscribeLocalEvent<PryableLockComponent, PryLockDoAfterEvent>(OnPryLockDoAfter);
        SubscribeLocalEvent<PryableLockComponent, ExaminedEvent>(OnExamined);
        SubscribeLocalEvent<PryableLockComponent, GetVerbsEvent<InteractionVerb>>(OnGetInteractionVerbs);
        SubscribeLocalEvent<PryableLockComponent, LockToggleAttemptEvent>(OnLockToggleAttempt);
    }

    private void OnExamined(Entity<PryableLockComponent> ent, ref ExaminedEvent args)
    {
        if (ent.Comp.LockDamaged)
            args.PushMarkup(Loc.GetString(ent.Comp.BrokenLockExamine));
    }

    private void OnLockToggleAttempt(Entity<PryableLockComponent> ent, ref LockToggleAttemptEvent args)
    {
        if (ent.Comp.LockBroken)
        {
            if (!args.Silent) // Only show the popup when actively attempting to toggle the lock, not when opening the context menu
                _popup.PopupPredicted(Loc.GetString(ent.Comp.BrokenLockAttemptPopup), null, ent, args.User, PopupType.SmallCaution);
            args.Cancelled = true;
        }
    }

    private void OnAfterInteractUsing(Entity<PryableLockComponent> ent, ref AfterInteractUsingEvent args)
    {
        if (args.Handled || !args.CanReach)
            return;

        if (!_tools.HasQuality(args.Used, ent.Comp.Quality))
            return;

        if (!TryComp<LockComponent>(ent, out var lockComp) || !_lock.IsLocked((ent, lockComp)))
            return;

        if (AttemptPrying(ent, args.User, args.Used))
            args.Handled = true;
    }

    private bool AttemptPrying(Entity<PryableLockComponent> ent, EntityUid user, EntityUid tool)
    {
        var doAfterArgs = new DoAfterArgs(EntityManager, user, ent.Comp.DoAfter, new PryLockDoAfterEvent(), ent, ent, tool)
        {
            BreakOnDamage = true,
            BreakOnDropItem = true,
            BreakOnMove = true,
            BreakOnHandChange = true,
            NeedHand = true,
        };

        return _doAfter.TryStartDoAfter(doAfterArgs);
    }

    private void OnPryLockDoAfter(Entity<PryableLockComponent> ent, ref PryLockDoAfterEvent args)
    {
        if (args.Handled || args.Cancelled)
            return;

        if (!TryComp<LockComponent>(ent, out var lockComp) || !_lock.IsLocked((ent, lockComp)))
            return;

        _lock.Unlock(ent, args.User, lockComp);
        ent.Comp.LockDamaged = true;

        _audio.PlayPredicted(ent.Comp.PrySound, ent, args.User);

        if (ent.Comp.PryingBreaksLock)
            ent.Comp.LockBroken = true;

        args.Handled = true;
    }
    public void OnGetInteractionVerbs(Entity<PryableLockComponent> ent, ref GetVerbsEvent<InteractionVerb> args)
    {
        if (!args.CanAccess || !args.CanInteract)
            return;

        if (!TryComp<LockComponent>(ent, out var lockComp))
            return;

        if (_lock.IsLocked((ent, lockComp)))
        {
            var disabled = args.Using == null || !_tools.HasQuality(args.Using.Value, ent.Comp.Quality);

            var used = args.Using;
            var user = args.User;

            InteractionVerb verb = new()
            {
                Act = () =>
                {
                    if (used != null)
                        AttemptPrying(ent, user, used.Value);
                },
                Disabled = disabled,
                Message = disabled ? Loc.GetString(ent.Comp.PryBlockedMessage, ("quality", ent.Comp.Quality)) : null,
                Text = Loc.GetString(ent.Comp.PryVerb),
            };

            args.Verbs.Add(verb);
        }
    }
}
