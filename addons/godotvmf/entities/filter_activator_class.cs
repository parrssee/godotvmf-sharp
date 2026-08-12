using Godot;

namespace GodotVMF;

[Tool]
public partial class filter_activator_class : filter_entity
{
    public string FilterClass => Entity.GetString("filterclass");
    public bool IsInverted => Entity.GetInt("Negated") == 1;

    public override bool IsPassed(Node3D node)
    {
        var targetEntity = GetEntity(node);
        if (targetEntity == null) return false;

        bool matches = NamesMatch(FilterClass, targetEntity.Entity.GetString("classname"));
        return IsInverted ? !matches : matches;
    }
}
