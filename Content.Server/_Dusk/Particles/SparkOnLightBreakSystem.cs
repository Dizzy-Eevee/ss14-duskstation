using Content.Server.Atmos.EntitySystems;
using Content.Shared._Dusk.Light;
using Content.Shared._Dusk.Particles;

namespace Content.Server._Dusk.Particles;

public sealed partial class SparkOnLightBreakSystem : EntitySystem
{
    [Dependency] private SharedTransformSystem _transform = default!;
    [Dependency] private AtmosphereSystem _atmos = default!;
    public override void Initialize()
    {
        SubscribeLocalEvent<SparkOnLightBreakComponent, LightBreakEvent>(OnLightBreak);
    }

    private void OnLightBreak(Entity<SparkOnLightBreakComponent> ent, ref LightBreakEvent args)
    {
        if (!TryComp(ent, out TransformComponent? transform) || transform.GridUid == null)
            return;

        _atmos.HotspotExpose(transform.GridUid.Value, _transform.GetGridTilePositionOrDefault((ent, transform)), ent.Comp.HotspotTemperature, ent.Comp.HotspotVolume);
    }
}
