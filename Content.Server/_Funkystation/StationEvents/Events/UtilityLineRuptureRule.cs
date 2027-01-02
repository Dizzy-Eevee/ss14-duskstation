using Content.Server.Chat.Systems;
using Content.Server.Fluids.EntitySystems;
using Content.Server.Pinpointer;
using Content.Server.StationEvents.Events;
using Content.Server._Funkystation.StationEvents.Components;
using Content.Shared.Atmos;
using Content.Shared.Chemistry.Components;
using Content.Shared.GameTicking.Components;
using Robust.Shared.Timing;
using Robust.Shared.Utility;
using Robust.Shared.Random;
using Content.Shared.Explosion.EntitySystems; // Dusk Change
using Robust.Shared.Audio; // Dusk Change

namespace Content.Server._Funkystation.StationEvents.Events;

public sealed partial class UtilityLineRuptureRule : StationEventSystem<UtilityLineRuptureRuleComponent>
{
    [Dependency] private NavMapSystem _navMap = null!;
    [Dependency] private SharedTransformSystem _transform = null!;
    [Dependency] private ChatSystem _chat = null!;
    [Dependency] private IGameTiming _timing = null!;
    [Dependency] private PuddleSystem _puddle = null!;
    [Dependency] private IRobustRandom _random = null!;
    [Dependency] private SharedExplosionSystem _explosion = null!; // Dusk Change: Boom :>

    protected override void Started(EntityUid uid, UtilityLineRuptureRuleComponent component, GameRuleComponent gameRule, GameRuleStartedEvent args)
    {
        base.Started(uid, component, gameRule, args);

        // Pick a reagent from the list
        if (component.PossibleReagents.Count > 0)
        {
            component.Reagent = _random.Pick(component.PossibleReagents);
        }

        if (!TryFindRandomTile(out _, out var targetStation, out _, out var targetCoords))
            return;

        component.TargetCoordinates = targetCoords;
        component.RuptureTime = _timing.CurTime + TimeSpan.FromSeconds(10);

        var mapCoords = _transform.ToMapCoordinates(targetCoords);
        var locationName = FormattedMessage.RemoveMarkupPermissive(_navMap.GetNearestBeaconString(mapCoords));

        {
            // Announce 10 seconds before it happens (if you weren't paying attention you get round removed bye)
            // Start Dusk Change: Announcement changes
            //var msg = Loc.GetString("utility-line-rupture-announcement", ("location", locationName));
            //_chat.DispatchStationAnnouncement(targetStation.Value, msg, Loc.GetString("utility-line-rupture-sender"), playDefaultSound: true, colorOverride: Color.FromHex("#f9a524"));
            var msg = Loc.GetString("utility-line-rupture-announcement-dusk", ("location", locationName));
            _chat.DispatchStationAnnouncement(targetStation.Value, msg, colorOverride: Color.Gold, announcementSound: new SoundPathSpecifier("/Audio/Announcements/attention.ogg"));
            // End Dusk Change
        }
    }

    protected override void ActiveTick(EntityUid uid, UtilityLineRuptureRuleComponent component, GameRuleComponent gameRule, float frameTime)
    {
        base.ActiveTick(uid, component, gameRule, frameTime);

        if (component.RuptureTime == null || _timing.CurTime < component.RuptureTime)
            return;

        component.RuptureTime = null;

        if (component.TargetCoordinates is not { } coords)
            return;

        // Set up the large spill
        var solution = new Solution();
        solution.AddReagent(component.Reagent, component.SpillVolume);

        if (_puddle.TrySpillAt(coords, solution, out var puddleUid))
        {
            _explosion.QueueExplosion(puddleUid, "Default", 10, 1, 1, canCreateVacuum: false); // Dusk Change: Boom :>
            // Ignite yum yum yum
            var fireEv = new TileFireEvent(1000f, 100f);
            RaiseLocalEvent(puddleUid, ref fireEv);
        }
    }
}
