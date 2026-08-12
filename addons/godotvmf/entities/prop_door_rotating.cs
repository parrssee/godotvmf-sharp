using System.Threading.Tasks;
using Godot;

namespace GodotVMF;

/// <summary>
/// Mirrors CPropDoorRotating/CBasePropDoor (props.cpp): a model-based hinge door, as opposed to
/// func_door_rotating's brush-based one. The real engine hardcodes rotation to local Z regardless
/// of the mapper's "axis" keyvalue, so unlike func_door_rotating there is no axis branching - always
/// rotates around Godot's up axis. Scoped out: blocking-avoidance (OnBlocked*/forceclosed/dmg/
/// health), hardware (NPC-animation cosmetic), per-skin lock visuals (not a real feature - m_nSkin
/// only selects a doorsounds.txt sound set), and the legacy same-targetname slave auto-link (the SDK
/// itself calls that a back-compat shim; slavename-based linking only).
/// </summary>
[Tool]
public partial class prop_door_rotating : prop_dynamic
{
    private enum DoorState { Closed, Opening, Open, Closing, Ajar }

    private const int FLAG_START_OPEN = 1;
    private const int FLAG_STARTS_LOCKED = 2048;
    private const int FLAG_SILENT = 4096;
    private const int FLAG_USE_CLOSES = 8192;
    private const int FLAG_IGNORE_USE = 32768;

    private DoorState _state = DoorState.Closed;
    private bool _isLocked;
    private Vector3 _initialRotation = Vector3.Zero;
    private Tween? _currentTween;
    private float _currentSign = 1f;
    private prop_door_rotating? _slave;
    private prop_door_rotating? _master;

    private string _soundMove = "";
    private string _soundOpen = "";
    private string _soundClose = "";
    private string _soundLocked = "";
    private string _soundUnlocked = "";

    public float Distance => Entity.GetFloat("distance", 90f);
    public float Speed => Entity.GetFloat("speed", 100f);
    public int SpawnPos => Entity.GetInt("spawnpos");
    public int OpenDir => Entity.GetInt("opendir");
    public float ReturnDelay => Entity.GetFloat("returndelay", -1f);

    private void PrecacheSounds()
    {
        _soundMove = GameBridge.PrecacheSound(this, Entity.GetString("soundmoveoverride"));
        _soundOpen = GameBridge.PrecacheSound(this, Entity.GetString("soundopenoverride"));
        _soundClose = GameBridge.PrecacheSound(this, Entity.GetString("soundcloseoverride"));
        _soundLocked = GameBridge.PrecacheSound(this, Entity.GetString("soundlockedoverride"));
        _soundUnlocked = GameBridge.PrecacheSound(this, Entity.GetString("soundunlockedoverride"));
    }

    public override void EntityReady()
    {
        _initialRotation = Rotation;
        _isLocked = HasFlag(FLAG_STARTS_LOCKED);
        PrecacheSounds();

        string slavename = Entity.GetString("slavename");
        if (!string.IsNullOrEmpty(slavename))
        {
            _slave = GetTarget(slavename) as prop_door_rotating;
            if (_slave != null) _slave._master = this;
        }

        if (HasFlag(FLAG_START_OPEN))
        {
            _state = DoorState.Open;
            Rotation = GetRotationFor(1f, 1f);
            return;
        }

        switch (SpawnPos)
        {
            case 1: // OpenForward
                _state = DoorState.Open;
                Rotation = GetRotationFor(1f, 1f);
                break;
            case 2: // OpenBack
                _state = DoorState.Open;
                Rotation = GetRotationFor(1f, -1f);
                break;
            case 3: // Ajar
                _state = DoorState.Ajar;
                Rotation = GetRotationFor(0.5f, 1f);
                break;
            default:
                _state = DoorState.Closed;
                break;
        }
    }

    private Vector3 GetRotationFor(float progress, float sign)
    {
        float rad = Distance / 180f * Mathf.Pi;
        return _initialRotation + new Vector3(0, rad, 0) * progress * sign;
    }

    /// <summary>
    /// Mirrors BeginOpening's away-from-activator test for opendir==0: picks the rotation sign
    /// that swings the door away from whoever triggered it. Falls back to ForwardOnly (+1) when no
    /// activator is known, e.g. an I/O-triggered Open() with no interacting player.
    /// </summary>
    private float ResolveDirectionSign(Node3D? activator)
    {
        if (OpenDir == 1) return 1f;
        if (OpenDir == 2) return -1f;
        if (activator == null) return 1f;

        var forward = -GlobalTransform.Basis.Z;
        float side = forward.Dot(activator.GlobalPosition) - forward.Dot(GlobalPosition);
        return side > 0f ? -1f : 1f;
    }

    private async Task MoveTo(float targetProgress, float sign)
    {
        var targetRotation = GetRotationFor(targetProgress, sign);
        _currentTween?.Stop();

        float moveTime = Distance / Mathf.Max(Speed, 0.01f);
        _currentTween = CreateTween();
        _currentTween.SetProcessMode(Tween.TweenProcessMode.Physics);
        _currentTween.TweenProperty(this, "rotation", targetRotation, moveTime);
        await ToSignal(_currentTween, Tween.SignalName.Finished);
        _currentTween = null;
    }

    private void PlaySoundIfNotSilent(string sound)
    {
        if (HasFlag(FLAG_SILENT) || string.IsNullOrEmpty(sound)) return;
        GameBridge.PlaySound(this, GlobalPosition, sound);
    }

    public async void Open(Variant _param = default) => await OpenInternal(null);

    private async Task OpenInternal(Node3D? activator)
    {
        if (_state == DoorState.Open) return;

        _currentSign = ResolveDirectionSign(activator);
        _state = DoorState.Opening;
        TriggerOutput("OnOpen");
        PlaySoundIfNotSilent(_soundMove);

        await MoveTo(1f, _currentSign);

        _state = DoorState.Open;
        TriggerOutput("OnFullyOpen");
        PlaySoundIfNotSilent(_soundOpen);

        if (_slave != null) await _slave.OpenInternal(activator);
        ScheduleAutoClose();
    }

    public async void Close(Variant _param = default) => await CloseInternal();

    private async Task CloseInternal()
    {
        if (_state == DoorState.Closed) return;

        _state = DoorState.Closing;
        TriggerOutput("OnClose");
        PlaySoundIfNotSilent(_soundMove);

        await MoveTo(0f, _currentSign);

        _state = DoorState.Closed;
        TriggerOutput("OnFullyClosed");
        PlaySoundIfNotSilent(_soundClose);

        if (_slave != null) await _slave.CloseInternal();
    }

    /// <summary>
    /// returndelay &lt; 0 disables auto-close (default), matching CBasePropDoor.
    /// </summary>
    private async void ScheduleAutoClose()
    {
        if (ReturnDelay < 0f) return;
        await ToSignal(GetTree().CreateTimer(ReturnDelay), SceneTreeTimer.SignalName.Timeout);
        if (_state == DoorState.Open) await CloseInternal();
    }

    public new void Toggle(Variant _param = default)
    {
        if (_state is DoorState.Closed or DoorState.Ajar) Open(_param);
        else Close(_param);
    }

    public void Lock(Variant _param = default)
    {
        _isLocked = true;
        TriggerOutput("OnLocked");
    }

    public void Unlock(Variant _param = default)
    {
        _isLocked = false;
        PlaySoundIfNotSilent(_soundUnlocked);
        TriggerOutput("OnUnlocked");
    }

    public void SetRotationDistance(Variant newDistance) => Entity["distance"] = newDistance;
    public void SetSpeed(Variant newSpeed) => Entity["speed"] = newSpeed;

    /// <summary>
    /// Simplified vs. CBasePropDoor::OnUse - no blocking system, no anim-event-driven opening.
    /// </summary>
    public void _interact(Node player)
    {
        if (HasFlag(FLAG_IGNORE_USE)) return;
        if (_master != null)
        {
            _master._interact(player);
            return;
        }

        if (_isLocked)
        {
            TriggerOutput("OnLockedUse");
            PlaySoundIfNotSilent(_soundLocked);
            return;
        }

        var activator = player as Node3D;

        switch (_state)
        {
            case DoorState.Closed:
            case DoorState.Ajar:
                _ = OpenInternal(activator);
                break;
            case DoorState.Open:
            case DoorState.Opening:
                if (HasFlag(FLAG_USE_CLOSES)) _ = CloseInternal();
                break;
            case DoorState.Closing:
                _ = OpenInternal(activator);
                break;
        }
    }
}
