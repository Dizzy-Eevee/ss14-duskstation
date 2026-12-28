using Content.Server.Atmos.EntitySystems;
using Content.Server.Popups;
using Content.Shared._Dusk.Particles;
using Content.Shared.Damage.Systems;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Player;
using Robust.Shared.Random;
using System.Linq;

namespace Content.Server._Dusk.Particles;

public sealed partial class SparkOnHitSystem : EntitySystem
{
    [Dependency] private SharedTransformSystem _transform = default!;
    [Dependency] private IRobustRandom _random = default!;
    [Dependency] private SharedAudioSystem _audio = default!;
    [Dependency] private AtmosphereSystem _atmos = default!;
    [Dependency] private PopupSystem _popup = default!;


    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<SparkOnHitComponent, DamageChangedEvent>(OnDamageChanged);
    }

    public void OnDamageChanged(Entity<SparkOnHitComponent> ent, ref DamageChangedEvent args)
    {
        if (args.DamageDelta != null && _random.Prob(Math.Clamp(((args.DamageDelta.GetTotal() - ent.Comp.MinDamage) / (ent.Comp.MaxDamage - ent.Comp.MinDamage) + ent.Comp.MinChance).Float(), 0, 1)))
        {
            if (ent.Comp.DamageTypes.Count > 0 &&
                args.DamageDelta.DamageDict.Where(x => ent.Comp.DamageTypes.Contains(x.Key) && x.Value > ent.Comp.MinDamage).Any() ||
                args.DamageDelta.GetTotal().Float() > ent.Comp.MinDamage)
            {
                DoParticles(ent, ref args);
                ExposeHotspot(ent);
            }
        }
    }

    private void DoParticles(Entity<SparkOnHitComponent> ent, ref DamageChangedEvent args)
    {
        var coords = _transform.GetMapCoordinates(ent.Owner);
        var colorOverride = ent.Comp.ColorOverride;
        _audio.PlayPvs(ent.Comp.Sound, ent.Owner);
        var ev = new SparkOnHitEvent(ent.Comp.Effect, coords, GetNetEntity(ent), colorOverride, ent.Comp.SpawnOffset, ent.Comp.LightColor, ent.Comp.LightRadius, ent.Comp.LightEnergy, ent.Comp.LightDuration);
        RaiseNetworkEvent(ev, Filter.Pvs(coords));
    }

    private void ExposeHotspot(Entity<SparkOnHitComponent> ent)
    {
        if (!TryComp(ent, out TransformComponent? transform) || transform.GridUid == null)
            return;
        _atmos.HotspotExpose(transform.GridUid.Value, _transform.GetGridTilePositionOrDefault((ent.Owner, transform)), ent.Comp.HotspotTemperature, ent.Comp.HotspotVolume);
    }
}
