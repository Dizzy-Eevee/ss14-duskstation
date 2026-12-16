using Content.Shared.Inventory;
using Content.Shared.Stunnable;
using Content.Shared.Throwing;
using Robust.Shared.Physics.Systems;
using Robust.Shared.Random;

namespace Content.Shared._Dusk.ThrowEquipmentOnStun;

public sealed class ThrowEquipmentOnStunSystem : EntitySystem
{
    [Dependency] private InventorySystem _inventory = default!;
    [Dependency] private ThrowingSystem _throwing = default!;
    [Dependency] private SharedPhysicsSystem _physics = default!;
    [Dependency] private SharedTransformSystem _transform = default!;
    [Dependency] private IRobustRandom _random = default!;

    public override void Initialize()
    {
        SubscribeLocalEvent<ThrowEquipmentOnStunComponent, StunnedEvent>(OnStunned);
    }

    private void OnStunned(Entity<ThrowEquipmentOnStunComponent> ent, ref StunnedEvent args)
    {
        if (
            !TryComp<InventoryComponent>(ent, out var inventory) ||
            !_inventory.TryGetSlotContainer(ent, ent.Comp.Slot, out var container, out _, inventory: inventory) ||
            container == null)
            return;

        var item = container.ContainedEntity;
        if (item == null || HasComp<NoThrowOnStunComponent>(item))
            return;

        if (!_inventory.TryUnequip(ent, ent.Comp.Slot, inventory: inventory, force: true))
            return;

        var velocity = _physics.GetMapLinearVelocity(ent).Length();
        if (velocity > 0) // If wearer is moving, inherit velocity
            _throwing.TryThrow(item.Value, (_transform.GetWorldRotation(ent) + Angle.FromDegrees(_random.NextDouble(0 - ent.Comp.AngleVariance, ent.Comp.AngleVariance))).ToWorldVec() * ent.Comp.ThrowDistance, velocity * ent.Comp.VelocityMultiplier, ent);
        else // If wearer is standing still, throw in a random direction
            _throwing.TryThrow(item.Value, _random.NextVector2(), 10, ent);
    }
}
