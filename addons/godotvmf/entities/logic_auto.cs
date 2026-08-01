using Godot;

namespace GodotVMF;

/// <summary>
/// Fires OnMapSpawn once when the map loads (CLogicAuto in game/server/logicauto.cpp).
/// OnNewGame/OnLoadGame/OnMapTransition/OnBackgroundMap/OnMultiNewMap/OnMultiNewRound and the
/// globalstate keyvalue have no equivalent in this codebase (no save/load or multiplayer-round
/// system) and are intentionally unsupported.
/// </summary>
[Tool]
public partial class logic_auto : VMFEntityNode
{
    private const int SF_AUTO_FIREONCE = 0x01;

    public override void EntityReady()
    {
        TriggerOutput("OnMapSpawn");
        if (HasFlag(SF_AUTO_FIREONCE)) Kill();
    }
}
