using System.Collections.Generic;
using Godot;

namespace GodotVMF;

[Tool]
public partial class prop_physics : prop_studio
{
    private const int FLAG_START_ASLEEP = 1;
    private const int FLAG_MOTIONDISABLED = 8;
    private const int FLAG_NO_COLLISIONS = 0x200000;

    private float MassScale => Entity.TryGetValue("massscale", out var v) && v.AsSingle() > 0f ? v.AsSingle() : 1.0f;

    // CPhysicsProp::CreateVPhysics produces exactly one IPhysicsObject: a single rigid body whose
    // collision is the compound of every convex piece in the model's .phy (props.cpp:2549) — unlike
    // a ragdoll, never one body per solid. Reuses the func_physbox.cs RigidBody3D idiom, but moves
    // the model's already-generated collision into it instead of rebuilding collision from scratch.
    public override void EntitySetup(VMFEntity entity)
    {
        base.EntitySetup(entity);

        var mi = ModelInstance;
        if (mi == null) return;

        var owner = GetOwner<Node>();
        var body = new RigidBody3D { Name = "body" };
        AddChild(body);
        body.Owner = owner;

        var staticBodies = new List<StaticBody3D>();
        CollectStaticBodies(mi, staticBodies);

        float mass = mi.HasMeta("mdl_mass") ? mi.GetMeta("mdl_mass").AsSingle() : 0f;
        if (mass <= 0f)
        {
            var size = mi.Mesh?.GetAabb().Size ?? Vector3.One;
            mass = size.X * size.Y * size.Z * 0.01f;
        }
        body.Mass = Mathf.Max(0.1f, mass * MassScale);

        mi.Reparent(body);
        mi.Owner = owner;

        foreach (var sb in staticBodies)
        {
            if (!HasFlag(FLAG_NO_COLLISIONS))
            {
                foreach (var child in sb.GetChildren())
                {
                    if (child is not CollisionShape3D cs) continue;
                    cs.Reparent(body);
                    cs.Owner = owner;
                }
            }
            sb.Free();
        }

        body.Sleeping = HasFlag(FLAG_START_ASLEEP);
        body.Freeze = HasFlag(FLAG_MOTIONDISABLED);
    }

    private static void CollectStaticBodies(Node node, List<StaticBody3D> result)
    {
        foreach (Node child in node.GetChildren())
        {
            if (child is StaticBody3D sb) result.Add(sb);
            CollectStaticBodies(child, result);
        }
    }
}
