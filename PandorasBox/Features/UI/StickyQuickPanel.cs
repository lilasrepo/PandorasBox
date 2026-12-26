using Dalamud.Game.Addon.Lifecycle;
using Dalamud.Game.Addon.Lifecycle.AddonArgTypes;
using ECommons.DalamudServices;
using FFXIVClientStructs.FFXIV.Component.GUI;
using PandorasBox.FeaturesSetup;
using Strings = PandorasBox.Resources.Features.UI.UIStrings;

namespace PandorasBox.Features.UI;

internal unsafe class StickyQuickPanel : Feature {
    public override string Name => Strings.StickyQuickPanel_Name;
    public override string Description => Strings.StickyQuickPanel_Description;
    public override FeatureType FeatureType => FeatureType.UI;

    public override void Enable() {
        Svc.AddonLifecycle.RegisterListener(AddonEvent.PostSetup, "QuickPanel", PreventCloseEvent);
        base.Enable();
    }

    public override void DrawDebug() {
        var addon = DebugTools.Addon("QuickPanel");
        if (addon == null) return;
        DebugTools.Check("Stays open through load screens", (addon->Flags1B4 & 0x16) == 0x16);
        if (DebugTools.Button("Apply to the open panel", (addon->Flags1B4 & 0x16) != 0x16))
            addon->Flags1B4 |= 0x16;
    }

    public override void Disable() {
        Svc.AddonLifecycle.UnregisterListener(AddonEvent.PostSetup, "QuickPanel", PreventCloseEvent);
        base.Disable();
    }

    private void PreventCloseEvent(AddonEvent type, AddonArgs args) {
        var addon = (AtkUnitBase*)args.Addon.Address;
        // porting-note(api13): DisableCloseOnLoadScreen is a newer-CS name; CS 6966 has only the raw Flags1B4.
        // These are the bits upstream itself set before the rename (pre-f02c5728 code, ran on TC).
        addon->Flags1B4 |= 0x16;
    }
}
