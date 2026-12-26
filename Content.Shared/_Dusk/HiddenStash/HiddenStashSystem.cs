using Content.Shared.DoAfter;
using Content.Shared.Examine;
using Content.Shared.Hands.EntitySystems;
using Content.Shared.Interaction;
using Content.Shared.Mind;
using Content.Shared.Popups;
using Content.Shared.Roles;
using Content.Shared.Verbs;
using Content.Shared.Whitelist;
using Robust.Shared.Audio.Systems;

namespace Content.Shared._Dusk.HiddenStash;

public sealed partial class HiddenStashSystem : EntitySystem
{
    [Dependency] private SharedDoAfterSystem _doAfter = default!;
    [Dependency] private SharedRoleSystem _roles = default!;
    [Dependency] private SharedTransformSystem _transform = default!;
    [Dependency] private SharedHandsSystem _hands = default!;
    [Dependency] private SharedMindSystem _mind = default!;
    [Dependency] private EntityWhitelistSystem _whitelist = default!;
    [Dependency] private SharedAudioSystem _audio = default!;
    [Dependency] private SharedPopupSystem _popup = default!;
    [Dependency] private SharedInteractionSystem _interact = default!;

    public override void Initialize()
    {
        SubscribeLocalEvent<HiddenStashComponent, InteractUsingEvent>(OnInteractUsing);
        SubscribeLocalEvent<HiddenStashComponent, HiddenStashDoAfter>(OnSearch);
        SubscribeLocalEvent<HiddenStashComponent, GetVerbsEvent<InteractionVerb>>(OnGetInteractionVerbs);
        SubscribeLocalEvent<HiddenStashComponent, ExaminedEvent>(OnExamined);
    }

    private void OnInteractUsing(Entity<HiddenStashComponent> ent, ref InteractUsingEvent args)
    {
        if (args.Handled)
            return;

        if (!CanSearch(ent, args.User, args.Used))
            return;

        args.Handled = TrySearch(ent, args.User, args.Used);
    }

    private bool TrySearch(Entity<HiddenStashComponent> ent, EntityUid user, EntityUid? used)
    {
        var doAfterArgs = new DoAfterArgs(EntityManager, user, ent.Comp.DoAfter, new HiddenStashDoAfter(), ent)
        {
            BreakOnDamage = true,
            BreakOnDropItem = true,
            BreakOnHandChange = true,
            BreakOnMove = true,
            BreakOnWeightlessMove = true,
            NeedHand = true,
            RequireCanInteract = true
        };
        var doAfter = _doAfter.TryStartDoAfter(doAfterArgs);
        if (doAfter)
            _popup.PopupPredicted(Loc.GetString(ent.Comp.Popup, ("target", ent), ("tool", used != null ? used : user)), Loc.GetString(ent.Comp.PopupOthers, ("user", user), ("target", ent), ("tool", used != null ? used : user)), user, user, PopupType.Medium);
        return doAfter;
    }

    private void OnSearch(Entity<HiddenStashComponent> ent, ref HiddenStashDoAfter args)
    {
        if (args.Handled || args.Cancelled)
            return;

        var coords = _transform.GetMoverCoordinates(ent);
        var spawned = PredictedSpawnAtPosition(ent.Comp.Reward, coords);
        var pickedUp = _hands.TryPickupAnyHand(args.User, spawned, animate: ent.Comp.AnimatePickup);

        if (ent.Comp.SearchEffect != null)
            PredictedSpawnAtPosition(ent.Comp.SearchEffect.Value, pickedUp ? _transform.GetMoverCoordinates(args.User) : coords);
        _audio.PlayPredicted(ent.Comp.SearchSound, ent, args.User);

        ent.Comp.Searched = true;
        ent.Comp.SearchedBy.Add(args.User);
    }

    public void OnGetInteractionVerbs(Entity<HiddenStashComponent> ent, ref GetVerbsEvent<InteractionVerb> args)
    {
        if (!args.CanAccess || !args.CanInteract)
            return;

        if (!CanSearch(ent, args.User, args.Using))
            return;

        var user = args.User;
        var used = args.Using;

        InteractionVerb verb = new()
        {
            Act = () =>
            {
                TrySearch(ent, user, used != null ? used.Value : EntityUid.Invalid);
            },
            Text = Loc.GetString(ent.Comp.Verb),
            Icon = ent.Comp.VerbIcon
        };

        args.Verbs.Add(verb);
    }


    private bool CanSearch(Entity<HiddenStashComponent> ent, EntityUid user, EntityUid? used)
    {
        if (ent.Comp.OnlyOnceGlobal && ent.Comp.Searched)
            return false;

        if (ent.Comp.OnlyOncePerUser && ent.Comp.SearchedBy.Contains(user))
            return false;

        if (used == null && ent.Comp.ToolWhitelist != null)
            return false;

        if (used != null && !_whitelist.IsWhitelistPassOrNull(ent.Comp.ToolWhitelist, used.Value))
            return false;

        var mind = _mind.GetMind(user);
        if (ent.Comp.UserRoleWhitelist != null)
        {
            if (!TryComp<MindComponent>(mind, out var mindComp) || !_roles.MindHasRole((mind.Value, mindComp), ent.Comp.UserRoleWhitelist))
                return false;
        }

        return true;
    }

    private void OnExamined(Entity<HiddenStashComponent> ent, ref ExaminedEvent args)
    {
        if (ent.Comp.ExamineText == null)
            return;
        if (ent.Comp.OnlyOnceGlobal && ent.Comp.Searched)
            return;
        if (ent.Comp.OnlyOncePerUser && ent.Comp.SearchedBy.Contains(args.Examiner))
            return;
        if (!_interact.InRangeAndAccessible(args.Examiner, ent.Owner))
            return;

        args.PushMarkup(Loc.GetString(ent.Comp.ExamineText));
    }
}
