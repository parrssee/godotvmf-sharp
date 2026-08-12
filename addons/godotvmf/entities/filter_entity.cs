using Godot;

namespace GodotVMF;

[Tool]
public partial class filter_entity : VMFEntityNode
{
    public VMFEntityNode? GetEntity(Node? node)
    {
        while (node != null)
        {
            if (node is VMFEntityNode entity) return entity;
            node = node.GetParent();
        }
        return null;
    }

    public virtual bool IsPassed(Node3D node) => false;

    /// <summary>
    /// Mirrors CBaseEntity::NamesMatch (baseentity.cpp): case-insensitive exact match when the
    /// query has no wildcard; otherwise compares char-by-char and matches as soon as a '*' in the
    /// query is reached. Note this only matches through a '*' if both strings still have characters
    /// left to compare at that point - an exact-length query ending right where a trailing '*'
    /// would start does not match, matching the real engine's quirk.
    /// </summary>
    public static bool NamesMatch(string query, string actual)
    {
        actual ??= "";
        if (string.IsNullOrEmpty(query)) return string.IsNullOrEmpty(actual);
        if (query.IndexOf('*') < 0)
            return string.Equals(query, actual, System.StringComparison.OrdinalIgnoreCase);

        int qi = 0, ai = 0;
        while (qi < query.Length && ai < actual.Length)
        {
            if (query[qi] == '*') return true;
            if (char.ToLowerInvariant(query[qi]) != char.ToLowerInvariant(actual[ai])) return false;
            qi++;
            ai++;
        }
        return qi >= query.Length && ai >= actual.Length;
    }
}
