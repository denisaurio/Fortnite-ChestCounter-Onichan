using System.Reflection;

namespace ChestCounter;

/// <summary>
/// Pictures of the kawaii edition, embedded in the single-file executable.
/// GuiServer serves them from memory, so the .exe needs no extra files and the page state stays small.
/// </summary>
public static class WaifuAssets
{
    private static readonly Assembly Assembly = typeof(WaifuAssets).Assembly;

    public static byte[]? Bytes(string resourceName)
    {
        using var stream = Assembly.GetManifestResourceStream(resourceName);
        if (stream is null) return null;
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        return memory.ToArray();
    }

    public static byte[]? Character(string id) => Bytes($"ChestCounter.Assets.Characters.{id}.png");

    public static byte[]? Logo => Bytes("logo.png");
}
