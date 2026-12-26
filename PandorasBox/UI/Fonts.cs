using Dalamud.Bindings.ImGui;
using Dalamud.Interface.FontIdentifier;
using Dalamud.Interface.ManagedFontAtlas;
using ECommons.DalamudServices;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using Localization = PandorasBox.Resources.Localization;

namespace PandorasBox.UI;

/// <summary>
///     The font the plugin's windows use, and larger ones for headings, built at their own sizes. Drawing the normal font bigger stretches its
///     glyphs and blurs them; these have glyphs made for the size, so they stay sharp. Each follows the
///     font size the player has chosen in Dalamud, and the global UI scale on top of it.
///     Pushed like any other font: <c>using (Fonts.Title.Push())</c>.
///
///     All of them are made together by <see cref="Init"/> when the plugin loads. Each new font rebuilds the
///     plugin's whole font atlas, and swapping a rebuilt atlas in costs a long frame; made one at a time as
///     windows first opened, that meant a stutter for each. Made together, it's one build, before anything shows.
/// </summary>
internal static class Fonts {
    private static IFontHandle? body;
    private static IFontHandle? title;
    private static IFontHandle? large;
    private static IFontHandle? largeIcon;

    /// <summary>The default font, with the letters of the plugin's language when Dalamud is set to another.</summary>
    public static IFontHandle Body => body ??= Default("Body", 1f);

    /// <summary>The default font at 1.35x: a page's name in its header.</summary>
    public static IFontHandle Title => title ??= Default("Title", 1.35f);

    /// <summary>The default font at 1.25x: a smaller heading, such as the version in the patch notes.</summary>
    public static IFontHandle Large => large ??= Default("Large", 1.25f);

    /// <summary>The icon font at 1.25x: the icon beside a page's name in its header.</summary>
    public static IFontHandle LargeIcon => largeIcon ??= OwnAtlas("LargeIcon", tk =>
        tk.AddFontAwesomeIconFont(new SafeFontConfig { SizePx = Svc.PluginInterface.UiBuilder.DefaultFontSpec.SizePx * 1.25f }));

    // porting-note: TC-only. Dalamud's ImGui never finishes an atlas build, and leaks memory, when a font source starts
    // on a texture with no room for any of its glyphs. Each font gets its own atlas and the Chinese glyphs are packed
    // last, so every source starts with free space. Same as Lifestream's BadgeFontHandle.
    private static readonly List<IFontAtlas> atlases = [];
    private static readonly ushort[] BaseRanges = [0x0020, 0x33FF, 0];
    private static readonly ushort[] ChineseRanges = [0x3400, 0xFFEF, 0];

    private static IFontHandle OwnAtlas(string name, Action<IFontAtlasBuildToolkitPreBuild> build) {
        var atlas = Svc.PluginInterface.UiBuilder.CreateFontAtlas(FontAtlasAutoRebuildMode.Async, debugName: $"PandorasBox:{name}");
        atlases.Add(atlas);
        return atlas.NewDelegateFontHandle(e => e.OnPreBuild(tk => build(tk)));
    }

    private static IFontHandle Default(string name, float scale) => OwnAtlas(name, tk => {
        var px = Svc.PluginInterface.UiBuilder.DefaultFontSpec.SizePx * scale;
        if (Svc.PluginInterface.UiBuilder.DefaultFontSpec is not SingleFontSpec { FontId: SystemFontId } spec) {
            // A negative size is a multiple of the player's chosen font size
            var dalamudFont = tk.AddDalamudDefaultFont(-scale);
            AddExtraLetters(tk, dalamudFont, px);
            tk.Font = dalamudFont;
            return;
        }

        var font = (spec with { SizePx = px, GlyphRanges = BaseRanges }).AddToBuildToolkit(tk);
        tk.AddGameSymbol(new SafeFontConfig { SizePx = px, MergeFont = font });
        AddExtraLetters(tk, font, px);
        tk.AttachWindowsDefaultFont(CultureInfo.GetCultureInfo("zh-TW"), new SafeFontConfig {
            SizePx = px,
            GlyphRanges = ChineseRanges,
            MergeFont = font,
            GlyphOffset = new Vector2(0, MathF.Round(px * (spec.LineHeight - 1) / 2)),
        });
        tk.Font = font;
    });

    // porting-note: upstream takes these from DalamudAsset.NotoSansCjkRegular, which api13 does not ship.
    private static void AddExtraLetters(IFontAtlasBuildToolkitPreBuild tk, ImFontPtr font, float px) {
        foreach (var (languageCode, culture) in ExtraFonts) {
            tk.AttachWindowsDefaultFont(CultureInfo.GetCultureInfo(culture), new SafeFontConfig {
                SizePx = px,
                MergeFont = font,
                GlyphRanges = LettersNeededFor(languageCode).ToGlyphRange(),
            });
        }
    }

    // Dalamud's font has these languages' letters only while Dalamud itself is set to them.
    private static readonly (string LanguageCode, string Culture)[] ExtraFonts = [("tw", "zh-TW"), ("zh", "zh-CN"), ("ko", "ko-KR")];

    // The name is always needed, for the language list in the settings.
    private static string LettersNeededFor(string languageCode) {
        var name = Localization.Languages.First(x => x.Code == languageCode).Name;
        return Localization.IsCurrent(languageCode) ? name + Localization.AllText() : name;
    }

    /// <summary>Makes the fonts again for a new language; the old ones are used until the new ones are ready.</summary>
    public static void Rebuild() {
        foreach (var atlas in atlases)
            _ = atlas.BuildFontsAsync();
    }

    /// <summary>Makes every font at once, so the atlas is built a single time.</summary>
    public static void Init() {
        _ = Body;
        _ = Title;
        _ = Large;
        _ = LargeIcon;
    }

    public static void Dispose() {
        body?.Dispose();
        title?.Dispose();
        large?.Dispose();
        largeIcon?.Dispose();
        body = title = large = largeIcon = null;
        foreach (var atlas in atlases)
            atlas.Dispose();
        atlases.Clear();
    }
}
