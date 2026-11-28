using LUMOS.UI;

namespace LUMOS.Design.Aura;

/// <summary>
/// Canonical Aura presentation module for LUMOS (smartphone and desktop companion).
/// Provides a prismatic vertical-stripe wallpaper, smoked-glass widgets, customizable bespoke tactile
/// app icons with charcoal pill labels, a curved wave bottom dock, a top power control shade, and swipe-up lock screen.
/// </summary>
public static class AuraPresentationModule
{
    public const String PackId = "aura";

    public static IReadOnlyList<LumosAccentSwatch> AccentPalette => LumosPresentationRegistry.AuraAccentPalette;

    public static IReadOnlyList<LumosPresentationSetting> PersonalizationSettings =>
        LumosPresentationRegistry.AuraPersonalizationSettings;

    public static readonly LumosPresentationPack Pack = LumosPresentationRegistry.DefaultAuraPack;

    public static void RegisterAll()
    {
        LumosPresentationRegistry.RegisterPack(Pack);
    }
}
