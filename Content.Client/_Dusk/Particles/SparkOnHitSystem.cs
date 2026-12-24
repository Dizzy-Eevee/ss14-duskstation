using Content.Client._Starfall.Particles;
using Content.Client.Light.Components;
using Content.Shared._Dusk.Particles;
using Robust.Shared.Spawners;

namespace Content.Client._Dusk.Particles;

public sealed class SparkOnHitSystem : EntitySystem
{
    [Dependency] private readonly ParticleSystem _particles = default!;
    [Dependency] private SharedPointLightSystem _lights = null!;


    public override void Initialize()
    {
        SubscribeNetworkEvent<SparkOnHitEvent>(OnDamageChanged);
    }

    public void OnDamageChanged(SparkOnHitEvent args)
    {
        _particles.SpawnEffect(args.Effect, args.Coordinates, GetEntity(args.Entity), args.ColorOverride);

        var lightEntity = Spawn(null, args.Coordinates);
        var light = _lights.EnsureLight(lightEntity);
        light.NetSyncEnabled = false;
        _lights.SetCastShadows(lightEntity, false, light);
        _lights.SetColor(lightEntity, args.LightColor, light);
        _lights.SetRadius(lightEntity, args.LightRadius, light);
        _lights.SetEnergy(lightEntity, args.LightEnergy, light);

        AddComp(lightEntity, new TimedDespawnComponent
        {
            Lifetime = args.LightDuration,
        });
        AddComp(lightEntity, new LightFadeComponent
        {
            Duration = args.LightDuration,
        });
    }
}
