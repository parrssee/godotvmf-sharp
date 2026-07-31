using Godot;

namespace GodotVMF;

[Tool]
public partial class trigger_multiple : VMFEntityNode
{
    protected const int FLAG_CLIENTS = 1;
    protected const int FLAG_NPCS = 2;
    protected const int FLAG_PUSHABLES = 4;
    protected const int FLAG_PHYSICS = 8;
    protected const int FLAG_ALLOW_ALL = 0x40;

    public filter_entity? GetFilterEntity() => GetTarget(Entity.GetString("filtername")) as filter_entity;

    public override void EntitySetup(VMFEntity entity)
    {
        GetNode<CollisionShape3D>("area/collision").Shape = GetEntityShape();
    }

    public override void EntityReady()
    {
        var area = GetNode<Area3D>("area");
        area.BodyEntered += OnBodyEntered;
        area.BodyExited += OnBodyExited;
    }

    /// <summary>
    /// A configured filter is authoritative on its own, since existing maps rely on filter-only
    /// gating with spawnflags left at 0. The activator-type gate only applies when no filter is
    /// set, mirroring CBaseTrigger::PassesTriggerFilters for the flags-only case.
    /// </summary>
    protected bool PassesTriggerFilters(Node3D body)
    {
        var filter = GetFilterEntity();
        if (filter != null) return filter.IsPassed(body);

        bool isClient = Aliases.TryGetValue("!player", out var player) && player == body;
        return HasFlag(FLAG_ALLOW_ALL)
            || (HasFlag(FLAG_CLIENTS) && isClient)
            || (HasFlag(FLAG_PHYSICS) && body is RigidBody3D);
    }

    private void OnBodyEntered(Node3D body)
    {
        if (!PassesTriggerFilters(body)) return;
        TriggerOutput("OnTrigger");
        TriggerOutput("OnStartTouch");
    }

    private void OnBodyExited(Node3D body)
    {
        if (!PassesTriggerFilters(body)) return;
        TriggerOutput("OnEndTouch");
    }
}
