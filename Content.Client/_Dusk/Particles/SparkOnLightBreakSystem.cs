using Content.Client._Starfall.Particles;
using Content.Client.Light.Components;
using Content.Shared._Dusk.Light;
using Content.Shared._Dusk.Particles;
using Robust.Client.GameObjects;
using Robust.Shared.Random;
using Robust.Shared.Spawners;
using Robust.Shared.Timing;

namespace Content.Client._Dusk.Particles;

public sealed partial class SparkOnLightBreakSystem : EntitySystem
{
    [Dependency] private IRobustRandom _random = default!;
    [Dependency] private SharedPointLightSystem _lights = null!;
    [Dependency] private TransformSystem _transform = null!;
    [Dependency] private ParticleSystem _particles = null!;
    [Dependency] private IGameTiming _timing = null!;
    private readonly Dictionary<EntityUid, ActiveEmitter> _lightEmitters = new();
    public override void Initialize()
    {
        SubscribeNetworkEvent<LightBreakEvent>(OnBreak);
        SubscribeLocalEvent<SparkOnLightBreakComponent, PredictedLightBreakEvent>(OnPredictedBreak);
    }

    private void OnBreak(LightBreakEvent args)
    {
        EntityUid uid = GetEntity(args.Entity);
        if (!TryComp<SparkOnLightBreakComponent>(uid, out var comp))
            return;

        Entity<SparkOnLightBreakComponent> ent = (uid, comp);

        SpawnParticles(ent);
    }
    private void OnPredictedBreak(Entity<SparkOnLightBreakComponent> ent, ref PredictedLightBreakEvent args)
    {
        SpawnParticles(ent);
    }

    private void SpawnParticles(Entity<SparkOnLightBreakComponent> ent)
    {
        if (!_timing.IsFirstTimePredicted)
            return;

        if (!_lightEmitters.TryGetValue(ent.Owner, out var activeEmitter) || activeEmitter.Exhausted == true)
        {
            _particles.RemoveParticle(activeEmitter);
            var particle = ent.Comp.Effects[_random.Next(ent.Comp.Effects.Count)];
            var emitter = _particles.CreateParticle(particle, ent.Owner, ent.Comp.ColorOverride);
            _lightEmitters.Remove(ent.Owner);
            if (emitter != null)
                _lightEmitters.Add(ent.Owner, emitter);

            if (!TryComp(ent.Owner, out TransformComponent? transform))
                return;

            var lightEntity = Spawn(null, _transform.GetMapCoordinates(ent.Owner, transform));
            var light = _lights.EnsureLight(lightEntity);
            light.NetSyncEnabled = false;
            _lights.SetCastShadows(lightEntity, false, light);
            _lights.SetColor(lightEntity, ent.Comp.LightColor, light);
            _lights.SetRadius(lightEntity, ent.Comp.LightRadius, light);
            _lights.SetEnergy(lightEntity, ent.Comp.LightEnergy, light);

            AddComp(lightEntity, new TimedDespawnComponent
            {
                Lifetime = ent.Comp.LightDuration,
            });
            AddComp(lightEntity, new LightFadeComponent
            {
                Duration = ent.Comp.LightDuration,
            });
        }
    }

}
