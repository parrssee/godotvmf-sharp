using Godot;

namespace GodotVMF;

/// <summary>
/// Mirrors CTimerEntity (logicentities.cpp): a per-frame countdown rather than chained
/// SceneTreeTimer awaits, since AddToTimer/SubtractFromTimer need to adjust the remaining wait
/// directly.
/// </summary>
[Tool]
public partial class logic_timer : VMFEntityNode
{
    private const int FLAG_UPDOWN = 1;
    private const float MinInterval = 0.01f;

    private float _refireTime;
    private bool _useRandomTime;
    private float _lowerRandomBound;
    private float _upperRandomBound;
    private float _remaining;
    private bool _upDownState;

    public override void EntityReady()
    {
        _refireTime = Entity.GetFloat("RefireTime");
        _useRandomTime = Entity.GetInt("UseRandomTime") != 0;
        _lowerRandomBound = Entity.GetFloat("LowerRandomBound");
        _upperRandomBound = Entity.GetFloat("UpperRandomBound");

        if (!_useRandomTime && _refireTime < MinInterval) _refireTime = MinInterval;

        if (Enabled && (_refireTime > 0f || _useRandomTime))
            Enable();
        else
            Disable();
    }

    public override void _Process(double delta)
    {
        if (Engine.IsEditorHint()) return;
        if (!Enabled) return;

        _remaining -= (float)delta;
        if (_remaining <= 0f) FireTimer();
    }

    private void DoResetTimer()
    {
        if (_useRandomTime)
            _refireTime = (float)GD.RandRange(_lowerRandomBound, _upperRandomBound);
        _remaining = _refireTime;
    }

    public void FireTimer(Variant _param = default)
    {
        if (!Enabled) return;

        if (HasFlag(FLAG_UPDOWN))
        {
            TriggerOutput(_upDownState ? "OnTimerHigh" : "OnTimerLow");
            _upDownState = !_upDownState;
        }
        else
        {
            TriggerOutput("OnTimer");
        }

        DoResetTimer();
    }

    public void ResetTimer(Variant _param = default)
    {
        if (!Enabled) return;
        DoResetTimer();
    }

    public void RefireTime(Variant newInterval)
    {
        float value = Mathf.Max(newInterval.AsSingle(), MinInterval);
        if (!Mathf.IsEqualApprox(_refireTime, value))
        {
            _refireTime = value;
            DoResetTimer();
        }
    }

    public void AddToTimer(Variant secondsToAdd)
    {
        if (!Enabled) return;
        _remaining += secondsToAdd.AsSingle();
    }

    public void SubtractFromTimer(Variant secondsToSubtract)
    {
        if (!Enabled) return;
        _remaining = Mathf.Max(_remaining - secondsToSubtract.AsSingle(), 0f);
    }

    public new void Enable(Variant _param = default)
    {
        Enabled = true;
        DoResetTimer();
    }

    public new void Disable(Variant _param = default) => Enabled = false;

    public new void Toggle(Variant _param = default)
    {
        if (Enabled) Disable();
        else Enable();
    }
}
