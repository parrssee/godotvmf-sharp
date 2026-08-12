using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using Godot;

namespace GodotVMF;

public class VMTTransformer
{
    private readonly Dictionary<string, System.Action<Material, Variant>> _handlers;

    public VMTTransformer()
    {
        _handlers = new Dictionary<string, System.Action<Material, Variant>>
        {
            { "texturefilter",          Texturefilter },
            { "basetexture",            Basetexture },
            { "basetexture2",           Basetexture2 },
            { "bumpmap",                Bumpmap },
            { "bumpmap2",               Bumpmap2 },
            { "selfillum",              Selfillum },
            { "selfillummask",          Selfillummask },
            { "emissioncolor",          Emissioncolor },
            { "emissionenergy",         Emissionenergy },
            { "emissionoperator",       Emissionoperator },
            { "roughnesstexture",       Roughnesstexture },
            { "roughnesstexture2",      Roughnesstexture2 },
            { "roughnessfactor",        Roughnessfactor },
            { "roughnessfactor2",       Roughnessfactor2 },
            { "metalnesstexture",       Metalnesstexture },
            { "metalnesstexture2",      Metalnesstexture2 },
            { "ambientocclusiontexture",  Ambientocclusiontexture },
            { "ambientocclusiontexture2", Ambientocclusiontexture2 },
            { "bumpmapscale",           Bumpmapscale },
            { "nocull",                 Nocull },
            { "translucent",            Translucent },
            { "alphatest",              Alphatest },
            { "alphatestreference",     Alphatestreference },
            { "nextpass",               Nextpass },
            { "detail",                 Detail },
            { "detailblendmode",        Detailblendmode },
            { "detailscale",            Detailscale },
            { "surfaceprop",            Surfaceprop },
            { "basetexturetransform",   Basetexturetransform },
            { "basetexturetransform2",  Basetexturetransform2 },
            { "blendmodulatetexture",   Blendmodulatetexture },
            { "vertexcolor",            Vertexcolor },
            { "envmap",                 Envmap },
            { "envmaptint",             Envmaptint },
            { "envmapmask",             Envmapmask },
            { "alpha",                  Alpha },
            { "color",                  VmtColor },
            { "color2",                 VmtColor2 },
            { "additive",               Additive },
            { "ignorez",                Ignorez },
        };
    }

    public bool Has(string key) => _handlers.ContainsKey(key);
    public void Call(string key, Material material, Variant value) => _handlers[key](material, value);

    private static void Texturefilter(Material material, Variant value)
    {
        if (material is not BaseMaterial3D bm) return;
        string val = value.AsString().ToUpperInvariant();
        bm.TextureFilter = val switch
        {
            "NEAREST" => BaseMaterial3D.TextureFilterEnum.Nearest,
            "LINEAR" => BaseMaterial3D.TextureFilterEnum.Linear,
            "NEAREST_MIPMAP" => BaseMaterial3D.TextureFilterEnum.NearestWithMipmaps,
            "LINEAR_MIPMAP" => BaseMaterial3D.TextureFilterEnum.LinearWithMipmaps,
            "NEAREST_MIPMAP_ANISOTROPIC" => BaseMaterial3D.TextureFilterEnum.NearestWithMipmapsAnisotropic,
            "LINEAR_MIPMAP_ANISOTROPIC" => BaseMaterial3D.TextureFilterEnum.LinearWithMipmapsAnisotropic,
            _ => bm.TextureFilter,
        };
    }

    private static void Basetexture(Material material, Variant value)
        => material.Set("albedo_texture", Variant.From(VTFLoader.GetTexture(value.AsString())));

    private static void Basetexture2(Material material, Variant value)
        => material.Set("albedo_texture2", Variant.From(VTFLoader.GetTexture(value.AsString())));

    private static void Bumpmap(Material material, Variant value)
    {
        material.Set("normal_texture", Variant.From(VTFLoader.GetTexture(value.AsString())));
        if (material is BaseMaterial3D bm) bm.NormalEnabled = true;
        else material.Set("normal_enabled", true);
    }

    private static void Bumpmap2(Material material, Variant value)
        => material.Set("normal_texture2", Variant.From(VTFLoader.GetTexture(value.AsString())));

    private static void Selfillum(Material material, Variant value)
    {
        if (material is BaseMaterial3D bm) bm.EmissionEnabled = value.AsInt32() == 1;
        else material.Set("emission_enabled", value.AsInt32() == 1);
    }

    private static void Selfillummask(Material material, Variant value)
    {
        material.Set("emission_texture", Variant.From(VTFLoader.GetTexture(value.AsString())));
        if (material is BaseMaterial3D bm) bm.EmissionEnabled = true;
        else material.Set("emission_enabled", true);
    }

    private static void Emissioncolor(Material material, Variant value)
        => material.Set("emission", value);

    private static void Emissionenergy(Material material, Variant value)
        => material.Set("emission_energy_multiplier", value);

    private static void Emissionoperator(Material material, Variant value)
        => material.Set("emission_operator", value);

    private static void Roughnesstexture(Material material, Variant value)
        => material.Set("roughness_texture", Variant.From(VTFLoader.GetTexture(value.AsString())));

    private static void Roughnesstexture2(Material material, Variant value)
        => material.Set("roughness_texture2", Variant.From(VTFLoader.GetTexture(value.AsString())));

    private static void Roughnessfactor(Material material, Variant value)
        => material.Set("roughness", value);

    private static void Roughnessfactor2(Material material, Variant value)
        => material.Set("roughness2", value);

    private static void Metalnesstexture(Material material, Variant value)
        => material.Set("metallic_texture", Variant.From(VTFLoader.GetTexture(value.AsString())));

    private static void Metalnesstexture2(Material material, Variant value)
        => material.Set("metallic_texture2", Variant.From(VTFLoader.GetTexture(value.AsString())));

    private static void Ambientocclusiontexture(Material material, Variant value)
    {
        material.Set("ao_texture", Variant.From(VTFLoader.GetTexture(value.AsString())));
        if (material is BaseMaterial3D bm) bm.Set("ao_enabled", true);
    }

    private static void Ambientocclusiontexture2(Material material, Variant value)
    {
        material.Set("ao_texture2", Variant.From(VTFLoader.GetTexture(value.AsString())));
        if (material is BaseMaterial3D bm) bm.Set("ao_enabled", true);
    }

    private static void Bumpmapscale(Material material, Variant value)
        => material.Set("normal_scale", value);

    private static void Nocull(Material material, Variant value)
    {
        bool disabled = value.AsInt32() == 1;
        if (material is BaseMaterial3D bm)
            bm.CullMode = disabled ? BaseMaterial3D.CullModeEnum.Disabled : BaseMaterial3D.CullModeEnum.Back;
        else
            material.Set("cull_mode", disabled ? 0 : 1);
    }

    private static void Translucent(Material material, Variant value)
    {
        if (material is BaseMaterial3D bm)
            bm.Transparency = value.AsInt32() == 1
                ? BaseMaterial3D.TransparencyEnum.Alpha
                : BaseMaterial3D.TransparencyEnum.Disabled;
        else
            material.Set("transparency", value.AsInt32() == 1 ? 1.0f : 0.0f);
    }

    private static void Alphatest(Material material, Variant value)
    {
        if (material is BaseMaterial3D bm)
            bm.Transparency = value.AsInt32() == 1
                ? BaseMaterial3D.TransparencyEnum.AlphaScissor
                : BaseMaterial3D.TransparencyEnum.Disabled;
    }

    private static void Alphatestreference(Material material, Variant value)
    {
        if (material is BaseMaterial3D bm) bm.AlphaScissorThreshold = value.AsSingle();
    }

    private static void Nextpass(Material material, Variant value)
    {
        var shaderMat = VMTShaderBasedMaterial.Load("res://" + value.AsString() + ".gdshader");
        material.NextPass = shaderMat;
    }

    private static void Detail(Material material, Variant value)
    {
        if (material is not BaseMaterial3D bm) return;
        bm.DetailEnabled = true;
        bm.DetailAlbedo = VTFLoader.GetTexture(value.AsString());
    }

    private static void Detailblendmode(Material material, Variant value)
    {
        if (material is BaseMaterial3D bm)
            bm.DetailBlendMode = MapDetailBlendMode(value.AsInt32());
        else
            material.Set("detail_blend_mode", value);
    }

    // Source's $detailblendmode has ~12 modes; Godot's BlendModeEnum only has 4.
    // This is a documented approximation, not a 1:1 mapping.
    private static BaseMaterial3D.BlendModeEnum MapDetailBlendMode(int sourceMode) => sourceMode switch
    {
        0 or 8 => BaseMaterial3D.BlendModeEnum.Mul, // DECAL_MODULATE / MULTIPLY
        1 or 5 or 6 => BaseMaterial3D.BlendModeEnum.Add, // ADDITIVE variants
        _ => BaseMaterial3D.BlendModeEnum.Mix,
    };

    /// <summary>
    /// Maps to a UV scale multiplier on the detail layer's texcoord, Source default 4.0. Sibling
    /// keys detailblendfactor, envmapcontrast, envmapsaturation and normalmapalphaenvmapmask have
    /// no BaseMaterial3D equivalent and stay unimplemented without a custom shader. Same for
    /// envmaplightscale (not a real lightmappedgeneric parameter in either local Source SDK tree)
    /// and bumptransform (BaseMaterial3D has no UV-transform channel for normal_texture separate
    /// from uv1_scale/offset, which basetexturetransform already claims — aliasing them would
    /// clobber whichever key applies last rather than approximate the real per-map behavior).
    /// </summary>
    private static void Detailscale(Material material, Variant value)
    {
        if (material is not BaseMaterial3D bm) return;
        float scale = value.AsSingle();
        bm.Set("uv2_scale", new Vector3(scale, scale, 1f));
    }

    /// <summary>
    /// Plain constant alpha multiplier on the albedo color. Matches real Source: $alpha alone does
    /// not imply blending, so Transparency is intentionally left untouched here — that's the job
    /// of the separately-implemented translucent/alphatest keys.
    /// </summary>
    private static void Alpha(Material material, Variant value)
    {
        if (material is not BaseMaterial3D bm) return;
        var c = bm.AlbedoColor;
        c.A = Mathf.Clamp(value.AsSingle(), 0f, 1f);
        bm.AlbedoColor = c;
    }

    private static void Surfaceprop(Material material, Variant value)
        => material.SetMeta("surfaceprop", value);

    private static void Basetexturetransform(Material material, Variant value)
    {
        var t = VMTLoader.ParseTransform(value.AsString());
        if (t == null) return;
        material.Set("uv1_scale", new Vector3(t.Value.Scale.X, t.Value.Scale.Y, 1f));
        material.Set("uv1_offset", new Vector3(t.Value.Translate.X, t.Value.Translate.Y, 0f));
    }

    private static void Basetexturetransform2(Material material, Variant value)
    {
        var t = VMTLoader.ParseTransform(value.AsString());
        if (t == null) return;
        material.Set("uv1_scale2", new Vector3(t.Value.Scale.X, t.Value.Scale.Y, 1f));
        material.Set("uv1_offset2", new Vector3(t.Value.Translate.X, t.Value.Translate.Y, 0f));
    }

    private static void Vertexcolor(Material material, Variant value)
    {
        if (material is BaseMaterial3D bm) bm.VertexColorUseAsAlbedo = value.AsInt32() == 1;
    }

    private static void Envmap(Material material, Variant value)
    {
        // Approximation: Godot has no reflection-cubemap equivalent to $envmap, so we just
        // enable PBR reflections via metallic. $envmaptint (if present) scales this down.
        if (material is BaseMaterial3D bm) bm.Metallic = 1.0f;
    }

    // Matches the 3-number bracketed vector syntax (e.g. "[ .2 .2 .2 ]") that VDFParser leaves as a
    // raw string, since its UvRegex only matches the 4-number+scale UV-transform syntax.
    private static readonly Regex Bracket3Regex = new(
        @"\[\s*([-\d\.e]+)\s+([-\d\.e]+)\s+([-\d\.e]+)\s*\]", RegexOptions.Compiled);

    // Matches the legacy 0-255 curly-brace vector syntax (e.g. "{ 200 200 200 }"), also left as a
    // raw string by VDFParser for the same reason as the bracket syntax above.
    private static readonly Regex Curly3Regex = new(
        @"\{\s*([-\d\.e]+)\s+([-\d\.e]+)\s+([-\d\.e]+)\s*\}", RegexOptions.Compiled);

    private static void Envmaptint(Material material, Variant value)
    {
        if (material is not BaseMaterial3D bm) return;
        float magnitude = value.VariantType switch
        {
            Variant.Type.Vector3 => (value.AsVector3().X + value.AsVector3().Y + value.AsVector3().Z) / 3f,
            Variant.Type.Color => (value.AsColor().R + value.AsColor().G + value.AsColor().B) / 3f,
            Variant.Type.String => Bracket3TintMagnitude(value.AsString()),
            _ => 1.0f,
        };
        bm.Metallic = Mathf.Clamp(magnitude, 0f, 1f);
    }

    private static float Bracket3TintMagnitude(string raw)
    {
        var c = ParseVmtColor(Variant.From(raw));
        return (c.R + c.G + c.B) / 3f;
    }

    /// <summary>
    /// Shared color parser for VMT vector keyvalues ($color, $color2, $envmaptint). Handles both
    /// structurally-parsed Vector3/Color values from VDFParser and the raw-string bracket ("[ .8 .8
    /// .8 ]", 0-1 floats) and curly ("{ 200 200 200 }", 0-255 ints) forms it leaves untouched.
    /// </summary>
    private static Color ParseVmtColor(Variant value)
    {
        switch (value.VariantType)
        {
            case Variant.Type.Vector3:
                var v = value.AsVector3();
                return new Color(v.X, v.Y, v.Z);
            case Variant.Type.Color:
                return value.AsColor();
            case Variant.Type.String:
                string raw = value.AsString();
                var bracket = Bracket3Regex.Match(raw);
                if (bracket.Success)
                {
                    return new Color(
                        float.Parse(bracket.Groups[1].Value, CultureInfo.InvariantCulture),
                        float.Parse(bracket.Groups[2].Value, CultureInfo.InvariantCulture),
                        float.Parse(bracket.Groups[3].Value, CultureInfo.InvariantCulture));
                }
                var curly = Curly3Regex.Match(raw);
                if (curly.Success)
                {
                    return new Color(
                        float.Parse(curly.Groups[1].Value, CultureInfo.InvariantCulture) / 255f,
                        float.Parse(curly.Groups[2].Value, CultureInfo.InvariantCulture) / 255f,
                        float.Parse(curly.Groups[3].Value, CultureInfo.InvariantCulture) / 255f);
                }
                return Colors.White;
            default:
                return Colors.White;
        }
    }

    // Stock per-pixel reflection mask (lightmappedgeneric_dx9.cpp), distinct from the non-stock
    // convenience key "metalnesstexture". Only sets the texture slot, deliberately not also forcing
    // Metallic=1.0, so it composes with whichever of Envmap/Envmaptint last set the scalar instead of
    // introducing a second order-dependent clobber of its own.
    private static void Envmapmask(Material material, Variant value)
        => material.Set("metallic_texture", Variant.From(VTFLoader.GetTexture(value.AsString())));

    /// <summary>
    /// Universal shader param (BaseShader.cpp s_StandardParams), used to tint reused textures.
    /// Multiplies into AlbedoColor.R/G/B only, preserving whatever $alpha already set on .A since
    /// VMT keyvalue order isn't guaranteed.
    /// </summary>
    private static void VmtColor(Material material, Variant value)
    {
        if (material is not BaseMaterial3D bm) return;
        var tint = ParseVmtColor(value);
        var c = bm.AlbedoColor;
        c.R = tint.R;
        c.G = tint.G;
        c.B = tint.B;
        bm.AlbedoColor = c;
    }

    // No BaseMaterial3D equivalent (no AlbedoColor2) - only meaningful on
    // WorldVertexTransitionMaterial's blend shader, which exposes "albedo_color2" generically.
    private static void VmtColor2(Material material, Variant value)
        => material.Set("albedo_color2", ParseVmtColor(value));

    private static void Additive(Material material, Variant value)
    {
        if (material is not BaseMaterial3D bm) return;
        bm.BlendMode = value.AsInt32() == 1
            ? BaseMaterial3D.BlendModeEnum.Add
            : BaseMaterial3D.BlendModeEnum.Mix;
    }

    private static void Ignorez(Material material, Variant value)
    {
        if (material is BaseMaterial3D bm) bm.NoDepthTest = value.AsInt32() == 1;
    }

    private static void Blendmodulatetexture(Material material, Variant value)
    {
        var texture = VTFLoader.GetTexture(value.AsString());
        if (texture != null)
        {
            var srgbMeta = texture.GetMeta("srgb_conversion_method", Variant.From(0));
            bool processInShader = srgbMeta.AsInt32() == (int)VTFLoader.SRGBConversionMethod.ProcessInShader;
            material.Set("convert_to_srgb", processInShader);
        }
        material.Set("blend_modulate_texture", Variant.From(texture));
    }
}
