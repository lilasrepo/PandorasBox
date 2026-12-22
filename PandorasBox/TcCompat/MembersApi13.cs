// porting-note(api13): members upstream uses from a newer Dalamud / FFXIVClientStructs / Lumina, supplied as
// extension members so the feature files stay identical to upstream.

using Dalamud.Game.Addon.Lifecycle.AddonArgTypes;
using Dalamud.Plugin.Services;
using ECommons.DalamudServices;
using FFXIVClientStructs.FFXIV.Client.Game;
using FFXIVClientStructs.FFXIV.Client.UI;
using FFXIVClientStructs.FFXIV.Component.GUI;
using FFXIVClientStructs.Interop;
using Lumina.Excel.Sheets;
using System;
using System.Runtime.CompilerServices;
using ChildAddonInfo = FFXIVClientStructs.FFXIV.Component.GUI.AtkAddonControl.ChildAddonInfo;

namespace PandorasBox.TcCompat;

public readonly record struct ItemActionKind(uint RowId);

public static unsafe class MembersApi13 {
#pragma warning disable Dalamud001 // marked experimental on api13; upstream uses it as final API.
    private static IUnlockState? unlockState;
    public static IUnlockState UnlockState => unlockState ??= (IUnlockState)Svc.PluginInterface.GetService(typeof(IUnlockState))!;
#pragma warning restore Dalamud001

    extension(AddonReceiveEventArgs args) {
        public nint AtkEventData => args.Data;
    }

    extension(AddonArgs args) {
        // Dalamud 13 hands the (possibly changed) event type on to the original function, and event type 0 is one no window handles.
        public void PreventOriginal() {
            if (args is not AddonReceiveEventArgs eventArgs)
                throw new NotSupportedException("api13 can only stop ReceiveEvent");
            eventArgs.AtkEventType = 0;
        }
    }

    extension(ItemAction row) {
        public ItemActionKind Action => new(row.Type);
    }

    extension(ref AtkDragDropInterface dragDrop) {
        // Upstream's vfunc 14; 7.4 added one ahead of SetComponentNode (4 -> 5), so it's 13 here, as InventoryGrid's own update calls it.
        public void Cancel() {
            var self = (AtkDragDropInterface*)Unsafe.AsPointer(ref dragDrop);
            ((delegate* unmanaged<AtkDragDropInterface*, void>)(*(void***)self)[13])(self);
        }
    }

    extension(ref AtkComponentDragDrop slot) {
        // CS 6966 declares a targetNode parameter the game's function doesn't have (upstream fixed it in 2d06daa7b).
        public void AttachTooltip(AtkTooltipManager.AtkTooltipType type, ushort parentId, AtkTooltipManager.AtkTooltipArgs* tooltipArgs)
            => ((delegate* unmanaged<AtkComponentDragDrop*, AtkTooltipManager.AtkTooltipType, ushort, AtkTooltipManager.AtkTooltipArgs*, void>)AtkComponentDragDrop.MemberFunctionPointers.AttachTooltip)(
                (AtkComponentDragDrop*)Unsafe.AsPointer(ref slot), type, parentId, tooltipArgs);
    }

    extension(ref AtkInputManager input) {
        public bool IsTextInputActive {
            get => *((byte*)Unsafe.AsPointer(ref input) + 0x1896) != 0;
            set => *((byte*)Unsafe.AsPointer(ref input) + 0x1896) = value ? (byte)1 : (byte)0;
        }
    }

    extension(ref AddonInventoryExpansion window) {
        public AtkTextNode* SlotCountText => *(AtkTextNode**)((byte*)Unsafe.AsPointer(ref window) + 0x250);
        public Span<Pointer<ChildAddonInfo>> GridChildInfo => new((byte*)Unsafe.AsPointer(ref window) + 0x2F8, 4);
        public Span<Pointer<ChildAddonInfo>> EventGridChildInfo => new((byte*)Unsafe.AsPointer(ref window) + 0x318, 3);
        public ChildAddonInfo* CrystalGridChildInfo => *(ChildAddonInfo**)((byte*)Unsafe.AsPointer(ref window) + 0x330);
    }

    extension(ref MirageManager manager) {
        // Outfits can only be stored incomplete from game 7.4 on. Before that an outfit in the dresser always has every piece.
        // TODO at game 7.4: call the game's own function (upstream signature E8 ?? ?? ?? ?? 84 C0 75 ?? 0B F3).
        public bool IsSetSlotUnlocked(uint itemIndex, int slot) => slot >= 0 && manager.PrismBoxItemIds[(int)itemIndex] != 0;
    }
}
