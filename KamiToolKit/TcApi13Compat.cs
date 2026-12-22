// porting-note(api13): names KamiToolKit HEAD takes from FFXIVClientStructs 7.5 that CS 6966 spells differently.
global using AtkValueType = FFXIVClientStructs.FFXIV.Component.GUI.ValueType;
global using ModifierFlag = FFXIVClientStructs.FFXIV.Component.GUI.AtkEventData.AtkMouseData.ModifierFlag;
global using InputState = FFXIVClientStructs.FFXIV.Component.GUI.AtkEventData.AtkInputData.InputState;
global using SeVirtualKey = FFXIVClientStructs.FFXIV.Client.UI.SeVirtualKey;

using Dalamud.Game;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace KamiToolKit;

internal static unsafe class TcApi13Compat {
    // Upstream CS' signature for AtkUldManager.SetupText (one match on TC client 2026.11.05).
    private static readonly delegate* unmanaged<AtkUldManager*, void> setupText
        = (delegate* unmanaged<AtkUldManager*, void>)((ISigScanner)KamiToolKitLibrary.PluginInterface.GetService(typeof(ISigScanner))!).ScanText("40 56 48 83 EC 20 48 8B 41 10");

    public static void SetupText(ref this AtkUldManager manager) {
        fixed (AtkUldManager* ptr = &manager)
            setupText(ptr);
    }

    // CS 6966 leaves AtkComponentBase's vfunc 13 unnamed; the neighbours it does name (10, 14, 15, 17) sit at upstream's slots.
    public static void PlaySoundEffect(ref this AtkComponentBase component) {
        fixed (AtkComponentBase* ptr = &component)
            ((delegate* unmanaged<AtkComponentBase*, void>)(*(void***)ptr)[13])(ptr);
    }
}
