// Compile-time stand-in for the UnityEngine.CoreModule.dll that BepInEx generates on each player's PC.
// It only declares the few members the mod calls, so the mod can be built without any game files.
// It is never shipped: at runtime the real assembly is used.
using System;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine
{
    public class Object : Il2CppObjectBase
    {
        public Object(IntPtr pointer) : base(pointer) { }
        public string name { get => throw null; set => throw null; }
        public static void Destroy(Object obj) => throw null;
    }

    public class Texture : Object
    {
        public Texture(IntPtr pointer) : base(pointer) { }
        public TextureWrapMode wrapMode { get => throw null; set => throw null; }
        public FilterMode filterMode { get => throw null; set => throw null; }
    }

    public class RenderTexture : Texture
    {
        public RenderTexture(IntPtr pointer) : base(pointer) { }
        public RenderTexture(RenderTextureDescriptor desc) : base(IntPtr.Zero) => throw null;
        public bool Create() => throw null;
    }

    public struct RenderTextureDescriptor
    {
        public RenderTextureDescriptor(int width, int height) => throw null;
        public Experimental.Rendering.GraphicsFormat graphicsFormat { get => throw null; set => throw null; }
        public Experimental.Rendering.GraphicsFormat depthStencilFormat { get => throw null; set => throw null; }
        public Rendering.TextureDimension dimension { get => throw null; set => throw null; }
        public int volumeDepth { get => throw null; set => throw null; }
        public int msaaSamples { get => throw null; set => throw null; }
        public bool useMipMap { get => throw null; set => throw null; }
        public bool autoGenerateMips { get => throw null; set => throw null; }
        public bool enableRandomWrite { get => throw null; set => throw null; }
    }

    public static class Graphics
    {
        public static void CopyTexture(Texture src, int srcElement, int srcMip, Texture dst, int dstElement, int dstMip) => throw null;
    }

    public static class SystemInfo
    {
        public static Rendering.GraphicsDeviceType graphicsDeviceType => throw null;
        public static bool IsFormatSupported(Experimental.Rendering.GraphicsFormat format, Experimental.Rendering.GraphicsFormatUsage usage) => throw null;
    }

    public enum TextureWrapMode { Repeat = 0, Clamp = 1 }
    public enum FilterMode { Point = 0, Bilinear = 1 }
}

namespace UnityEngine.Rendering
{
    public enum GraphicsDeviceType { Null = 4 }
    public enum TextureDimension { Tex2DArray = 5 }
}

namespace UnityEngine.Experimental.Rendering
{
    public enum GraphicsFormat { None = 0, R8_UNorm = 5 }
    public enum GraphicsFormatUsage { Render = 16 }
}
