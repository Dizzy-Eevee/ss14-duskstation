using Content.Shared._Starfall.Particles;
using Robust.Shared.Audio;
using Robust.Shared.Prototypes;
using System.Numerics;

namespace Content.Shared._Dusk.Particles;

/// <summary>
/// Used to spawn particles when an entity is hit, with optional sound, at a random chance.
/// </summary>
[RegisterComponent]
public sealed partial class SparkOnHitComponent : Component
{
    /// <summary>
    /// Particle effect prototype to use.
    /// </summary>
    [DataField]
    [ViewVariables]
    public ProtoId<ParticleEffectPrototype> Effect = "SfWeldingSparksBurst";

    /// <summary>
    /// Optional color tint.
    /// </summary>
    [DataField]
    public Color? ColorOverride;

    /// <summary>
    ///  Scales emission rate and particle size.
    /// </summary>
    [DataField]
    public float Intensity = 1f;

    /// <summary>
    /// Local-space offset applied to the spawn origin..
    /// Useful for shifting the effect away from the entity's anchor point.
    /// </summary>
    [DataField]
    public Vector2 SpawnOffset;

    /// <summary>
    /// Minimum single-hit damage required to spark.
    /// </summary>
    [DataField]
    public float MinDamage = 8;

    /// <summary>
    /// The single-hit damage required for a 100% chance of a spark.
    /// </summary>
    [DataField]
    public float MaxDamage = 20;

    /// <summary>
    /// A list of damage types that are able to spark.
    /// </summary>
    [DataField]
    public HashSet<string> DamageTypes = [];

    /// <summary>
    /// The minimum chance of sparking (0-1).
    /// </summary>
    [DataField]
    public float MinChance = 0.05f;

    /// <summary>
    /// The sound to play when sparking.
    /// </summary>
    [DataField]
    public SoundSpecifier? Sound;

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
    public float LightRadius = 2f;

    /// <summary>
    /// Energy/intensity of the light to spawn.
    /// </summary>
    [DataField]
    public float LightEnergy = 4f;

    /// <summary>
    /// Duration of the light to spawn.
    /// </summary>
    [DataField]
    public float LightDuration = 0.18f;
}
