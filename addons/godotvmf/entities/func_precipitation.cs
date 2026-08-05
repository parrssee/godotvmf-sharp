using Godot;
using GodotDict = Godot.Collections.Dictionary;

namespace GodotVMF;

[Tool]
public partial class func_precipitation : VMFEntityNode
{
    protected const int PRECIP_RAIN = 0;
    protected const int PRECIP_SNOW = 1;
    protected const int PRECIP_ASH = 2;
    protected const int PRECIP_SNOWFALL = 3;

    // Real per-type fall speeds from Source's c_effects.cpp (RAIN_SPEED/SNOW_SPEED); ash has no
    // named constant there, it's a slow hand-tuned drift in CreateAshParticle.
    private const float RainSpeed = 425f;
    private const float SnowSpeed = 80f;
    private const float AshSpeed = 12f;

    // Tunable "particles per (m^2 * second) at full density" — not a literal port of Source's
    // RemapVal(renderamt, 0, 255, 0, 0.001) since that was calibrated against raw Hammer-unit
    // areas, not this addon's already-scaled brush AABBs. Tune in-editor if density looks off.
    private const float ParticleDensityConstant = 40f;
    private const int MinAmount = 4;
    private const int MaxAmount = 4000;

    private GpuParticles3D? _particles;

    public override int ApplyEntity(GodotDict e)
    {
        base.ApplyEntity(e);

        int precipType = e.GetInt("preciptype", PRECIP_RAIN);
        float densityScalar = Mathf.Clamp(e.GetInt("renderamt", 5), 0, 255) / 255f;
        var colorVec = e.GetVector3("rendercolor", new Vector3(100f, 100f, 100f));
        byte tintR = (byte)colorVec.X, tintG = (byte)colorVec.Y, tintB = (byte)colorVec.Z;

        var aabb = GetMesh(lods: false)?.GetAabb() ?? new Aabb(-Vector3.One, Vector3.One * 2f);
        float scale = VMFConfig.Import.Scale;
        float footprint = Mathf.Max(1f, aabb.Size.X * aabb.Size.Z);
        float heightSpan = Mathf.Max(0.5f, aabb.Size.Y);

        _particles = GetNode<GpuParticles3D>("particles");
        _particles.Position = aabb.Position + aabb.Size / 2f;
        _particles.VisibilityAabb = new Aabb(-aabb.Size / 2f, aabb.Size);

        var material = new ParticleProcessMaterial
        {
            EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Box,
            EmissionBoxExtents = aabb.Size / 2f,
            Direction = Vector3.Down,
            Gravity = Vector3.Zero,
        };

        var mesh = new QuadMesh();
        var meshMaterial = new StandardMaterial3D
        {
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            DisableReceiveShadows = true,
        };

        float fallSpeed;
        switch (precipType)
        {
            case PRECIP_ASH:
                fallSpeed = AshSpeed * scale;
                material.Spread = 25f;
                material.InitialVelocityMin = fallSpeed * 0.5f;
                material.InitialVelocityMax = fallSpeed;
                material.TurbulenceEnabled = true;
                material.TurbulenceNoiseStrength = 4f * scale;
                material.TurbulenceNoiseScale = 1.5f;
                material.AngleMin = 0f;
                material.AngleMax = 360f;
                material.AngularVelocityMin = -20f;
                material.AngularVelocityMax = 20f;
                material.Color = Color.Color8(tintR, tintG, tintB, 217);
                mesh.Size = new Vector2(0.02f, 0.02f);
                meshMaterial.BillboardMode = BaseMaterial3D.BillboardModeEnum.Particles;
                break;

            case PRECIP_SNOW:
            case PRECIP_SNOWFALL:
                fallSpeed = SnowSpeed * scale;
                material.Spread = 5f;
                material.InitialVelocityMin = fallSpeed * 0.8f;
                material.InitialVelocityMax = fallSpeed;
                material.OrbitVelocityMin = -0.15f;
                material.OrbitVelocityMax = 0.15f;
                material.TurbulenceEnabled = true;
                material.TurbulenceNoiseStrength = 3f * scale;
                material.TurbulenceNoiseScale = 4f;
                material.ScaleCurve = MakeCurveTexture(1f, 0f);
                material.AlphaCurve = MakeCurveTexture(25f / 255f, 1f);
                material.Color = Color.Color8(tintR, tintG, tintB);
                mesh.Size = new Vector2(0.03f, 0.03f);
                meshMaterial.BillboardMode = BaseMaterial3D.BillboardModeEnum.Particles;
                break;

            default: // Rain
                fallSpeed = RainSpeed * scale;
                material.Spread = 1f;
                material.InitialVelocityMin = fallSpeed;
                material.InitialVelocityMax = fallSpeed;
                material.Color = Color.Color8(tintR, tintG, tintB, 102);
                mesh.Size = new Vector2(0.01f, 0.4f);
                meshMaterial.BillboardMode = BaseMaterial3D.BillboardModeEnum.FixedY;
                break;
        }

        float lifetime = Mathf.Clamp(heightSpan / fallSpeed, 1f, 30f);

        mesh.Material = meshMaterial;
        _particles.ProcessMaterial = material;
        _particles.DrawPass1 = mesh;
        _particles.Lifetime = lifetime;
        _particles.Amount = Mathf.Clamp(
            Mathf.RoundToInt(footprint * lifetime * densityScalar * ParticleDensityConstant),
            MinAmount, MaxAmount);
        _particles.Emitting = Enabled;

        return 0;
    }

    private static CurveTexture MakeCurveTexture(float start, float end)
    {
        var curve = new Curve();
        curve.AddPoint(new Vector2(0f, start));
        curve.AddPoint(new Vector2(1f, end));
        return new CurveTexture { Curve = curve };
    }

    public new void Enable(Variant _param = default)
    {
        base.Enable(_param);
        if (_particles != null) _particles.Emitting = true;
    }

    public new void Disable(Variant _param = default)
    {
        base.Disable(_param);
        if (_particles != null) _particles.Emitting = false;
    }

    public new void Toggle(Variant _param = default)
    {
        base.Toggle(_param);
        if (_particles != null) _particles.Emitting = Enabled;
    }
}
