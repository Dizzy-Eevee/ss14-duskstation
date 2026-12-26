using Content.Shared.Examine;
using Content.Shared.Interaction;
using Content.Shared.Lock;
using Content.Shared.Popups;
using Content.Shared.Tools.Systems;
using Content.Shared.Verbs;
using Robust.Shared.Audio.Systems;

namespace Content.Shared._Dusk.Lock;

public sealed partial class PryableLockSystem : EntitySystem
{
    [Dependency] private SharedToolSystem _tools = default!;
    [Dependency] private LockSystem _lock = default!;
    [Dependency] private SharedAudioSystem _audio = default!;
    [Dependency] private SharedPopupSystem _popup = default!;
    public override void Initialize()
    {
        SubscribeLocalEvent<PryableLockComponent, AfterInteractUsingEvent>(OnAfterInteractUsing);
        SubscribeLocalEvent<PryableLockComponent, InteractUsingEvent>(OnInteractUsing);
        SubscribeLocalEvent<PryableLockComponent, PryLockDoAfterEvent>(OnPryLockDoAfter);
        SubscribeLocalEvent<PryableLockComponent, RepairLockDoAfterEvent>(OnRepairLockDoAfter);
        SubscribeLocalEvent<PryableLockComponent, ExaminedEvent>(OnExamined);
        SubscribeLocalEvent<PryableLockComponent, GetVerbsEvent<InteractionVerb>>(OnGetInteractionVerbs);
        SubscribeLocalEvent<PryableLockComponent, LockToggleAttemptEvent>(OnLockToggleAttempt);
    }

    private void OnExamined(Entity<PryableLockComponent> ent, ref ExaminedEvent args)
    {
        if (ent.Comp.LockBroken)
            args.PushMarkup(Loc.GetString(ent.Comp.BrokenLockExamine));
        if (ent.Comp.LockDamaged)
            args.PushMarkup(Loc.GetString(ent.Comp.DamagedLockExamine));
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

        if (!TryComp<LockComponent>(ent, out var lockComp) || !_lock.IsLocked((ent, lockComp)))
            return;

        if (_tools.HasQuality(args.Used, ent.Comp.PryQuality))
            args.Handled = AttemptPrying(ent, args.User, args.Used);
    }

    private void OnInteractUsing(Entity<PryableLockComponent> ent, ref InteractUsingEvent args)
    {
        if (args.Handled)
            return;

        if (_tools.HasQuality(args.Used, ent.Comp.RepairQuality) && (ent.Comp.LockBroken && ent.Comp.CanRepair || ent.Comp.LockDamaged && ent.Comp.RepairingFixesDamage))
        {
            AttemptRepair(ent, args.User, args.Used);
            args.Handled = true;
        }
    }

    private bool AttemptPrying(Entity<PryableLockComponent> ent, EntityUid user, EntityUid tool)
    {
        return _tools.UseTool(tool, user, ent, ent.Comp.PryDoAfter, ent.Comp.PryQuality, new PryLockDoAfterEvent(), ent.Comp.PryFuelCost);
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

    private bool AttemptRepair(Entity<PryableLockComponent> ent, EntityUid user, EntityUid tool)
    {
        return _tools.UseTool(tool, user, ent, ent.Comp.RepairDoAfter, ent.Comp.RepairQuality, new RepairLockDoAfterEvent(), ent.Comp.RepairFuelCost);
    }

    private void OnRepairLockDoAfter(Entity<PryableLockComponent> ent, ref RepairLockDoAfterEvent args)
    {
        if (args.Handled || args.Cancelled)
            return;

        if (ent.Comp.RepairingFixesDamage)
            ent.Comp.LockDamaged = false;
        ent.Comp.LockBroken = false;
        _popup.PopupPredicted(Loc.GetString(ent.Comp.RepairFinishedPopup, ("target", ent.Owner), ("tool", args.Used!)), null, ent, args.User);

        args.Handled = true;
    }

    public void OnGetInteractionVerbs(Entity<PryableLockComponent> ent, ref GetVerbsEvent<InteractionVerb> args)
    {
        if (!args.CanAccess || !args.CanInteract)
            return;

        if (_lock.IsLocked(ent.Owner) && !ent.Comp.LockDamaged)
        {
            var disabled = args.Using == null || !_tools.HasQuality(args.Using.Value, ent.Comp.PryQuality);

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
                Message = disabled ? Loc.GetString(ent.Comp.PryBlockedMessage, ("quality", ent.Comp.PryQuality)) : null,
                Text = Loc.GetString(ent.Comp.PryVerb),
            };

            args.Verbs.Add(verb);
        }

        if (ent.Comp.LockBroken && ent.Comp.CanRepair || ent.Comp.LockDamaged && ent.Comp.RepairingFixesDamage)
        {
            var disabled = args.Using == null || !_tools.HasQuality(args.Using.Value, ent.Comp.RepairQuality);

            var used = args.Using;
            var user = args.User;

            InteractionVerb verb = new()
            {
                Act = () =>
                {
                    if (used != null)
                        AttemptRepair(ent, user, used.Value);
                },
                Disabled = disabled,
                Message = disabled ? Loc.GetString(ent.Comp.RepairBlockedMessage, ("quality", ent.Comp.RepairQuality)) : null,
                Text = Loc.GetString(ent.Comp.RepairVerb),
            };

            args.Verbs.Add(verb);
        }

    }
}
