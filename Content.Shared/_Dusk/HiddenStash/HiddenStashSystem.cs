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
using Robust.Shared.Network;
using Robust.Shared.Random;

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
    [Dependency] private IRobustRandom _random = default!;
    [Dependency] private INetManager _net = default!;

    public override void Initialize()
    {
        SubscribeLocalEvent<HiddenStashComponent, ComponentInit>(OnComponentInit);
        SubscribeLocalEvent<HiddenStashComponent, InteractHandEvent>(OnInteractHand);
        SubscribeLocalEvent<HiddenStashComponent, InteractUsingEvent>(OnInteractUsing);
        SubscribeLocalEvent<HiddenStashComponent, HiddenStashDoAfter>(OnSearch);
        SubscribeLocalEvent<HiddenStashComponent, GetVerbsEvent<InteractionVerb>>(OnGetInteractionVerbs);
        SubscribeLocalEvent<HiddenStashComponent, ExaminedEvent>(OnExamined);
    }

    private void OnComponentInit(Entity<HiddenStashComponent> ent, ref ComponentInit args)
    {
        if (_net.IsClient) // Only run randomness on the server to avoid misprediction
            return;

        var newStashes = new List<HiddenStash>(ent.Comp.Stashes);
        foreach (var stash in ent.Comp.Stashes)
        {
            if (!_random.Prob(stash.Chance))
                newStashes.Remove(stash);
        }
        ent.Comp.Stashes = newStashes;
        Dirty(ent);
    }

    private void OnInteractHand(Entity<HiddenStashComponent> ent, ref InteractHandEvent args)
    {
        if (args.Handled)
            return;


        foreach (var stash in ent.Comp.Stashes)
        {
            if (!stash.EmptyHandSearches)
                continue;
            if (CanSearch(stash, args.User))
            {
                args.Handled = TrySearch(ent, stash, args.User);
                break;
            }
        }
    }

    private void OnInteractUsing(Entity<HiddenStashComponent> ent, ref InteractUsingEvent args)
    {
        if (args.Handled)
            return;

        foreach (var stash in ent.Comp.Stashes)
        {
            if (stash.ToolWhitelist == null)
                continue; // Don't allow searching with a tool if no tool is required
            if (CanSearch(stash, args.User, args.Used))
            {
                args.Handled = TrySearch(ent, stash, args.User, args.Used);
                break;
            }
        }
    }

    private bool TrySearch(Entity<HiddenStashComponent> ent, HiddenStash stash, EntityUid user, EntityUid? used = null)
    {
        var doAfterArgs = new DoAfterArgs(EntityManager, user, stash.DoAfter, new HiddenStashDoAfter() { Stash = stash }, ent)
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
            _popup.PopupPredicted(Loc.GetString(stash.Popup, ("target", ent), ("tool", used != null ? used : user)), Loc.GetString(stash.PopupOthers, ("user", user), ("target", ent), ("tool", used != null ? used : user)), user, user, PopupType.Medium);
        return doAfter;
    }

    private void OnSearch(Entity<HiddenStashComponent> ent, ref HiddenStashDoAfter args)
    {
        if (args.Handled || args.Cancelled)
            return;

        var coords = _transform.GetMoverCoordinates(ent);
        var spawned = PredictedSpawnAtPosition(args.Stash.Reward, coords);
        var pickedUp = _hands.TryPickupAnyHand(args.User, spawned, animate: args.Stash.AnimatePickup);

        if (args.Stash.SearchEffect != null)
            PredictedSpawnAtPosition(args.Stash.SearchEffect.Value, pickedUp ? _transform.GetMoverCoordinates(args.User) : coords);
        _audio.PlayPredicted(args.Stash.SearchSound, ent, args.User);

        ent.Comp.Stashes.Remove(args.Stash);
        Dirty(ent); // Manual dirty to avoid mispredicts
        args.Handled = true;
    }

    public void OnGetInteractionVerbs(Entity<HiddenStashComponent> ent, ref GetVerbsEvent<InteractionVerb> args)
    {
        if (!args.CanAccess || !args.CanInteract)
            return;

        Dictionary<string, InteractionVerb> verbs = [];

        var user = args.User;
        var used = args.Using;

        foreach (var stash in ent.Comp.Stashes)
        {
            if (CanSearch(stash, user, used))
            {
                InteractionVerb verb = new()
                {
                    Act = () =>
                    {
                        TrySearch(ent, stash, user, used);
                    },
                    Text = Loc.GetString(stash.Verb),
                    Icon = stash.VerbIcon
                };
                verbs.TryAdd(stash.Identifier, verb);
            }
        }

        foreach (var verb in verbs)
            args.Verbs.Add(verb.Value);
    }


    private bool CanSearch(HiddenStash stash, EntityUid user, EntityUid? used = null)
    {
        if (used == null && stash.ToolWhitelist != null)
            return false;

        if (used != null && !_whitelist.IsWhitelistPassOrNull(stash.ToolWhitelist, used.Value))
            return false;

        var mind = _mind.GetMind(user);
        if (stash.UserRoleWhitelist != null)
            if (!TryComp<MindComponent>(mind, out var mindComp) || !_roles.MindHasRole((mind.Value, mindComp), stash.UserRoleWhitelist))
                return false;

        return true;
    }

    private void OnExamined(Entity<HiddenStashComponent> ent, ref ExaminedEvent args)
    {
        Dictionary<string, LocId> examines = [];
        foreach (var stash in ent.Comp.Stashes)
        {
            if (stash.ExamineText != null && _interact.InRangeAndAccessible(args.Examiner, ent.Owner))
                examines.TryAdd(stash.Identifier, stash.ExamineText.Value);
        }

        foreach (var examine in examines)
            args.PushMarkup(Loc.GetString(examine.Value));
    }

    public void AddStash(Entity<HiddenStashComponent?> ent, HiddenStash stash)
    {
        if (!Resolve(ent.Owner, ref ent.Comp))
            return;

        ent.Comp.Stashes.Add(stash);
        Dirty(ent);
        return;
    }

    public bool TryRemoveStash(Entity<HiddenStashComponent?> ent, HiddenStash stash)
    {
        if (!Resolve(ent.Owner, ref ent.Comp))
            return false;

        var result = ent.Comp.Stashes.Remove(stash);
        Dirty(ent);
        return result;
    }
}
