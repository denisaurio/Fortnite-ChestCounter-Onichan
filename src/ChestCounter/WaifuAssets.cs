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

    /// <summary>Local reward art, matched by the prize id from content.json.</summary>
    public static byte[]? Reward(string id) => Bytes($"ChestCounter.Assets.Rewards.{id}.png");

    /// <summary>Short fish.audio clip for a companion, generated once and shipped inside the exe.</summary>
    public static byte[]? Voice(string id) => Bytes($"ChestCounter.Assets.Voices.{id}.mp3");

    public static byte[]? Logo => Bytes("logo.png");
    public static byte[]? FortniteMap => Bytes("fortnite-map.png");
    public static byte[]? MapPin => Bytes("map-pin.png");
    public static byte[]? MapPinCutout => Bytes("map-pin-cutout.png");
}
