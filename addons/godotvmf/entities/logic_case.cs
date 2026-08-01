using Godot;

namespace GodotVMF;

/// <summary>
/// Multi-branch output dispatcher (CLogicCase, game/server/logicentities.cpp): stringifies the
/// InValue input, case-insensitively matches it against up to 16 Case01..Case16 keyvalues, and
/// fires the first matching OnCase01..OnCase16 output, or OnDefault if none match. PickRandom/
/// PickRandomShuffle inputs exist in real Source but are out of scope here.
/// </summary>
[Tool]
public partial class logic_case : VMFEntityNode
{
    private const int CaseCount = 16;

    public void InValue(Variant value)
    {
        string v = value.AsString();
        for (int i = 1; i <= CaseCount; i++)
        {
            string key = "Case" + i.ToString("D2");
            if (!Entity.TryGetValue(key, out var caseVal)) continue;
            string caseStr = caseVal.AsString();
            if (string.IsNullOrEmpty(caseStr)) continue;

            if (string.Equals(caseStr, v, System.StringComparison.OrdinalIgnoreCase))
            {
                TriggerOutput("OnCase" + i.ToString("D2"));
                return;
            }
        }

        TriggerOutput("OnDefault");
    }
}
