using Content.Shared._Starfall.Particles;
using Robust.Shared.Prototypes;

namespace Content.Shared._Dusk.Particles;

[RegisterComponent]
public sealed partial class SparkOnLightBreakComponent : Component
{
    /// <summary>
    /// The list of particle effects to spawn. One will be chosen from at random.
    /// </summary>
    [DataField(required: true)]
    public List<ProtoId<ParticleEffectPrototype>> Effects = [];

    /// <summary>
    /// Optional color tint applied to the spawned particles.
    /// </summary>
    [DataField]
    public Color? ColorOverride;

    /// <summary>
    /// Temperature (K) of the hotspot when sparking.
    /// </summary>
    [DataField]
    public float HotspotTemperature = 800f;

    /// <summary>
    /// Volume of the hotspot when sparking.
    /// </summary>
    [DataField]
    public float HotspotVolume = 50f;

    /// <summary>
    /// Color of the light to spawn.
    /// </summary>
    [DataField]
    public Color LightColor = Color.FromHex("#FFD16A");

    /// <summary>
    /// Radius of the light to spawn.
    /// </summary>
    [DataField]
    public float LightRadius = 1.5f;

    /// <summary>
    /// Energy/intensity of the light to spawn.
    /// </summary>
    [DataField]
    public float LightEnergy = 4f;

    /// <summary>
    /// Duration of the light to spawn.
    /// </summary>
    [DataField]
    public float LightDuration = 0.32f;
}
