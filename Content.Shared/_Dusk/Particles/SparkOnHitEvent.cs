using Content.Shared._Starfall.Particles;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;
using System.Numerics;

namespace Content.Shared._Dusk.Particles;

[Serializable, NetSerializable]
public sealed class SparkOnHitEvent : EntityEventArgs
{
    public MapCoordinates Coordinates;
    public ProtoId<ParticleEffectPrototype> Effect;
    public NetEntity Entity;
    public Color? ColorOverride;
    public Vector2? SpawnOffset;
    public Color LightColor;
    public float LightRadius;
    public float LightEnergy;
    public float LightDuration;
    public SparkOnHitEvent(ProtoId<ParticleEffectPrototype> effect, MapCoordinates coords, NetEntity ent, Color? colorOverride, Vector2? spawnOffset, Color lightColor, float lightRadiuus, float lightEnergy, float lightDuration)
    {
        Effect = effect;
        Coordinates = coords;
        Entity = ent;
        ColorOverride = colorOverride;
        SpawnOffset = spawnOffset;
        LightColor = lightColor;
        LightRadius = lightRadiuus;
        LightEnergy = lightEnergy;
        LightDuration = lightDuration;
    }
}
