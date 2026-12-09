using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Archipelago.MultiClient.Net.Enums;
using ShogunShowdown.Archipelago.Config;
using UnityEngine;

namespace ShogunShowdown.Archipelago.Core;

public sealed class SpriteLoader
{
    private const string EmbeddedLogoResource = "ShogunShowdown.Archipelago.Assets.ap_logo.png";

    private readonly PluginConfig _config;
    private readonly Dictionary<string, Sprite> _cache = new(StringComparer.OrdinalIgnoreCase);
    private Sprite? _defaultLogoSprite;

    public SpriteLoader(PluginConfig config)
    {
        _config = config;
    }

    public Sprite GetDefaultLogo()
    {
        if (_defaultLogoSprite != null)
        {
            return _defaultLogoSprite;
        }

        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(EmbeddedLogoResource);
        if (stream != null)
        {
            using var ms = new MemoryStream();
            stream.CopyTo(ms);
            var sprite = CreateSpriteFromBytes(ms.ToArray());
            if (sprite != null)
            {
                _defaultLogoSprite = sprite;
                return _defaultLogoSprite;
            }
        }

        // Fallback 1x1 white sprite if embedded resource is ever missing
        var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        _defaultLogoSprite = Sprite.Create(tex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f), 32f);
        return _defaultLogoSprite;
    }

    public Sprite GetItemSprite(string gameName, string itemName, ItemFlags flags)
    {
        return TryGetCustomItemSprite(gameName, itemName, flags) ?? GetDefaultLogo();
    }

    public Sprite? TryGetCustomItemSprite(string gameName, string itemName, ItemFlags flags)
    {
        string baseDir = GetSpritesDirectory();
        if (!Directory.Exists(baseDir))
        {
            return null;
        }

        string safeGame = Sanitize(gameName);
        string safeItem = Sanitize(itemName);
        string classification = GetClassificationKey(flags);

        string[] candidates =
        {
            Path.Combine(baseDir, safeGame, safeItem + ".png"),
            Path.Combine(baseDir, safeItem + ".png"),
            Path.Combine(baseDir, classification + ".png"),
            Path.Combine(baseDir, safeGame, "default.png")
        };

        foreach (string path in candidates)
        {
            if (_cache.TryGetValue(path, out var cached))
            {
                return cached;
            }

            if (File.Exists(path))
            {
                try
                {
                    byte[] bytes = File.ReadAllBytes(path);
                    var sprite = CreateSpriteFromBytes(bytes);
                    if (sprite != null)
                    {
                        _cache[path] = sprite;
                        return sprite;
                    }
                }
                catch (Exception ex)
                {
                    Plugin.Logger.LogWarning($"Failed to load custom sprite '{path}': {ex.Message}");
                }
            }
        }

        return null;
    }

    private string GetSpritesDirectory()
    {
        string pluginDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? ".";
        string configured = _config.CustomSpritesFolder.Value;
        return Path.IsPathRooted(configured) ? configured : Path.Combine(pluginDir, configured);
    }

    private static Sprite? CreateSpriteFromBytes(byte[] pngBytes)
    {
        var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        if (!ImageConversion.LoadImage(tex, pngBytes))
        {
            return null;
        }
        tex.filterMode = FilterMode.Point;
        float ppu = Math.Max(tex.width, tex.height) * 1.45f;
        return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), ppu);
    }

    private static string GetClassificationKey(ItemFlags flags)
    {
        if ((flags & ItemFlags.Advancement) != 0) return "progression";
        if ((flags & ItemFlags.NeverExclude) != 0) return "useful";
        if ((flags & ItemFlags.Trap) != 0) return "trap";
        return "filler";
    }

    private static string Sanitize(string name)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var chars = name.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
        {
            if (Array.IndexOf(invalid, chars[i]) >= 0)
            {
                chars[i] = '_';
            }
        }
        return new string(chars).Trim();
    }
}
