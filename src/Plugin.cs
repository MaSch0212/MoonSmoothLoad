using System;
using System.Runtime.InteropServices;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using BepInEx.Unity.IL2CPP.Hook;
using Il2CppInterop.Runtime;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace MoonSmoothLoad;

// When a terrain piece loads, Moon Sweepers creates one large dust texture for it (up to ~1200 layers,
// ~80 MB). The original code fills it with zeros in RAM and uploads all of that, twice, in one frame,
// before the real dust is added a few layers at a time. That upload is the freeze.
// This creates the same texture directly on the graphics card, so there is nothing to upload.
// Saves, dust data and networking are not touched. If anything goes wrong, the original code runs.
[BepInPlugin("masch0212.moonsmoothload", "MoonSmoothLoad", BuildVersion.Value)]
public class SmoothLoad : BasePlugin
{
    public override void Load()
    {
        GpuPages.Log = Log;
        if (!Config.Bind("Loading", "FastDustTextures", true, "Create the dust textures directly on the graphics card.").Value) { Log.LogInfo("switched off in the config"); return; }
        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) { Log.LogInfo("no graphics card in use (server); nothing to do"); return; }
        if (!SystemInfo.IsFormatSupported(GraphicsFormat.R8_UNorm, GraphicsFormatUsage.Render)) { Log.LogWarning("R8 render textures not supported; nothing changed"); return; }
        try { GpuPages.Install(); Log.LogInfo("fast dust textures on"); }
        catch (Exception e) { Log.LogWarning("nothing changed: " + e.Message); }
    }
}

public static unsafe class GpuPages
{
    // static void GrowPages(ref Texture2DArray array, ref int capacity, int wanted, string name)
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate void Grow(IntPtr* array, int* capacity, int wanted, IntPtr name, IntPtr method);
    [DllImport("GameAssembly")] static extern IntPtr il2cpp_class_get_method_from_name(IntPtr klass, byte* name, int args);
    [DllImport("GameAssembly")] static extern void il2cpp_gc_wbarrier_set_field(IntPtr obj, IntPtr* target, IntPtr value);

    public static ManualLogSource Log;
    public static bool On = true;
    public static int Created, Fallbacks;
    const int PageSize = 257;
    static Grow replacement, original;
    static INativeDetour detour;

    public static void Install()
    {
        IntPtr klass = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MoonCleaners", "MoonCleanMask");
        IntPtr method = IntPtr.Zero;
        if (klass != IntPtr.Zero) fixed (byte* n = System.Text.Encoding.ASCII.GetBytes("GrowPages\0")) method = il2cpp_class_get_method_from_name(klass, n, 4);
        if (method == IntPtr.Zero) throw new MissingMethodException("MoonCleanMask.GrowPages not found; a game update probably changed it");
        IntPtr code = *(IntPtr*)method;
        CheckCode((byte*)code);
        replacement = Replace;
        detour = INativeDetour.CreateAndApply(code, replacement, out original);
    }

    // Only replace the exact code this was written for: 257x257 layers in TextureFormat.R8 (63).
    static void CheckCode(byte* c)
    {
        bool size = false, format = false;
        for (int i = 0; i < 200; i++)
        {
            if (c[i] == 0xBA && *(int*)(c + i + 1) == PageSize) size = true;
            if (c[i] == 0xC7 && c[i + 1] == 0x44 && c[i + 2] == 0x24 && c[i + 3] == 0x20 && *(int*)(c + i + 4) == 63) format = true;
        }
        if (!size || !format) throw new InvalidOperationException("GrowPages looks different; a game update probably changed it");
    }

    static void Replace(IntPtr* array, int* capacity, int wanted, IntPtr name, IntPtr method)
    {
        RenderTexture made = null;
        if (On)
        {
            try
            {
                var d = new RenderTextureDescriptor(PageSize, PageSize) { graphicsFormat = GraphicsFormat.R8_UNorm, depthStencilFormat = GraphicsFormat.None, dimension = TextureDimension.Tex2DArray,
                    volumeDepth = wanted, msaaSamples = 1, useMipMap = false, autoGenerateMips = false, enableRandomWrite = false };
                made = new RenderTexture(d);
                made.name = IL2CPP.Il2CppStringToManaged(name); made.wrapMode = TextureWrapMode.Clamp; made.filterMode = FilterMode.Bilinear;
                if (!made.Create()) throw new InvalidOperationException("texture was not created");
                Texture old = *array == IntPtr.Zero ? null : new Texture(*array);
                if (old is not null)
                {
                    int keep = Math.Min(*capacity, wanted);
                    for (int i = 0; i < keep; i++) Graphics.CopyTexture(old, i, 0, made, i, 0);
                    UnityEngine.Object.Destroy(old);
                }
                *capacity = wanted;
                il2cpp_gc_wbarrier_set_field(IntPtr.Zero, array, made.Pointer);
                Created++;
                return;
            }
            catch (Exception e)
            {
                if (made is not null) try { UnityEngine.Object.Destroy(made); } catch { }
                if (Fallbacks++ == 0) Log?.LogWarning("using the original code instead: " + e.Message);
                if (Fallbacks >= 3) On = false;
            }
        }
        original(array, capacity, wanted, name, method);
    }
}
