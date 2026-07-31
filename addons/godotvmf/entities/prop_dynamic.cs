using Godot;

namespace GodotVMF;

[Tool]
public partial class prop_dynamic : prop_studio
{
    private const int FLAG_NO_VPHYSICS = 128;
    private const int FLAG_DISABLE_COLLISION = 256;

    /// <summary>
    /// CDynamicProp is always a persistent node, never merged like prop_static, and only ever
    /// gets static collision, never a simulated rigid body (props.cpp:1874-2028).
    /// </summary>
    public override void EntitySetup(VMFEntity entity)
    {
        base.EntitySetup(entity);

        if (!HasFlag(FLAG_NO_VPHYSICS) && !HasFlag(FLAG_DISABLE_COLLISION)) return;

        var mi = ModelInstance;
        if (mi == null) return;

        GetOwner<Node>()?.SetEditableInstance(mi, true);
        foreach (var child in mi.GetChildren())
        {
            if (child is StaticBody3D sb) sb.Free();
        }
    }
}
