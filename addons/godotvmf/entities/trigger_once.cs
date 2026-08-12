using Godot;

namespace GodotVMF;

[Tool]
public partial class trigger_once : VMFEntityNode
{
    public override void EntitySetup(VMFEntity entity)
    {
        GetNode<CollisionShape3D>("area/collision").Shape = GetEntityShape();
    }

    public override void EntityReady()
    {
        // NOTE: Call deferred is used to prevent unexpected trigger after player spawn
        CallDeferred(GodotObject.MethodName.Call, "ConnectBodyEntered");
    }

    private void ConnectBodyEntered()
    {
        GetNode<Area3D>("area").BodyEntered += OnBodyEntered;
    }

    /// <summary>
    /// A configured filter is authoritative on its own; otherwise falls back to the original
    /// unconditional-player-pass behavior (no activator-type spawnflag gate) since real map
    /// content here relies on that when no filtername is set.
    /// </summary>
    public filter_entity? GetFilterEntity() => GetTarget(Entity.GetString("filtername")) as filter_entity;

    private bool PassesTriggerFilters(Node3D body)
    {
        var filter = GetFilterEntity();
        if (filter != null) return filter.IsPassed(body);
        return Aliases.TryGetValue("!player", out var player) && player == body;
    }

    private void OnBodyEntered(Node3D body)
    {
        if (!Enabled) return;
        if (PassesTriggerFilters(body))
        {
            GD.Print("Triggered by player");
            TriggerOutput("OnTrigger");
            QueueFree();
        }
    }
}
