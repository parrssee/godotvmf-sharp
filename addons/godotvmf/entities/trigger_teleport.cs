using Godot;

namespace GodotVMF;

/// <summary>
/// Teleport volume (CTriggerTeleport, game/server/triggers.cpp). With a landmark set, preserves
/// the toucher's offset relative to it; without one, snaps straight to target's transform. Real
/// Source doesn't zero velocity here either (kept as-is, not a gap to fix).
/// </summary>
[Tool]
public partial class trigger_teleport : trigger_multiple
{
    private const int SF_TELEPORT_PRESERVE_ANGLES = 0x20;

    public override void EntityReady()
    {
        base.EntityReady();
        GetNode<Area3D>("area").BodyEntered += OnTeleportBodyEntered;
    }

    private void OnTeleportBodyEntered(Node3D body)
    {
        if (!PassesTriggerFilters(body)) return;

        var target = GetTarget(Entity.GetString("target"));
        if (target == null) return;

        var landmark = GetTarget(Entity.GetString("landmark"));
        if (landmark != null)
        {
            body.GlobalPosition = target.GlobalPosition + (body.GlobalPosition - landmark.GlobalPosition);
            return;
        }

        body.GlobalPosition = target.GlobalPosition;
        if (!HasFlag(SF_TELEPORT_PRESERVE_ANGLES))
            body.Rotation = target.Rotation;
    }
}
