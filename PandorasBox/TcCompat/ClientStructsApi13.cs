global using PandorasBox.TcCompat;
using FFXIVClientStructs.FFXIV.Client.UI.Arrays;
using FFXIVClientStructs.FFXIV.Component.GUI;
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// Structs upstream takes from a newer FFXIVClientStructs than api13 ships (CS 6966). Layouts are upstream
// ClientStructs' own; unless noted, every offset below was matched against the TC client 2026.11.05 executable. Drop this file once
// the reference ClientStructs has them.
namespace PandorasBox.TcCompat;

[StructLayout(LayoutKind.Explicit, Size = 0x40)]
public unsafe struct AgentInclusionShop {
    [FieldOffset(0x00)] public FFXIVClientStructs.FFXIV.Client.UI.Agent.AgentInterface AgentInterface;
    [FieldOffset(0x38)] public void* Data;

    public static AgentInclusionShop* Instance()
        => (AgentInclusionShop*)FFXIVClientStructs.FFXIV.Client.UI.Agent.AgentModule.Instance()->GetAgentByInternalId(FFXIVClientStructs.FFXIV.Client.UI.Agent.AgentId.InclusionShop);
}

// Not matched against the executable: upstream's offsets, on an AtkUnitBase that is 0x238 on both sides.
[StructLayout(LayoutKind.Explicit, Size = 0x248)]
public unsafe struct AddonSalvageAutoDialog {
    [FieldOffset(0x238)] public AtkComponentButton* EndDesynthesisButton;
    [FieldOffset(0x240)] public bool IsDesynthesizing;
}

[StructLayout(LayoutKind.Explicit, Size = 897 * 4)]
public unsafe struct InventoryRetainerNumberArray {
    [FieldOffset(0)] private uint tabIndices;
    [FieldOffset(4)] private InventoryNumberArray.InventoryItemNumberArray firstItem;

    public readonly ushort FirstTabIndex => (ushort)(tabIndices >> 8);

    public Span<InventoryNumberArray.InventoryItemNumberArray> Items
        => new(Unsafe.AsPointer(ref firstItem), 140);
}

[StructLayout(LayoutKind.Explicit, Size = 0x268)]
public unsafe struct AddonQTEMash {
    [FieldOffset(0x238)] public uint State;
    [FieldOffset(0x258)] public AtkComponentGaugeBar* ProgressBar;
    [FieldOffset(0x262)] public ushort FillProgress;
    [FieldOffset(0x264)] public ushort FillMax;

    private const string CompleteSig = "E8 ?? ?? ?? ?? 33 C9 E8 ?? ?? ?? ?? 33 D2 48 8B CF";
    private static delegate* unmanaged<AddonQTEMash*, void> complete;

    public void Complete() {
        if (complete == null)
            complete = (delegate* unmanaged<AddonQTEMash*, void>)ECommons.DalamudServices.Svc.SigScanner.ScanText(CompleteSig);
        complete((AddonQTEMash*)Unsafe.AsPointer(ref this));
    }
}

[StructLayout(LayoutKind.Explicit, Size = 0x278)]
public struct AddonQTEKeep {
    [FieldOffset(0x238)] public uint State;
    [FieldOffset(0x268)] public float Progress;
}

public unsafe struct AgentFreeCompanyChest {
    private const string MoveItemInChestSig = "E9 ?? ?? ?? ?? 84 C0 75 5C";
    private static delegate* unmanaged<AgentFreeCompanyChest*, FFXIVClientStructs.FFXIV.Client.Game.InventoryType, uint, FFXIVClientStructs.FFXIV.Client.Game.InventoryType, uint, void> moveItemInChest;

    public static AgentFreeCompanyChest* Instance()
        => (AgentFreeCompanyChest*)FFXIVClientStructs.FFXIV.Client.UI.Agent.AgentModule.Instance()->GetAgentByInternalId(FFXIVClientStructs.FFXIV.Client.UI.Agent.AgentId.FreeCompanyChest);

    public void MoveItemInChest(FFXIVClientStructs.FFXIV.Client.Game.InventoryType sourceInventory, uint sourceSlot,
        FFXIVClientStructs.FFXIV.Client.Game.InventoryType destinationInventory, uint destinationSlot) {
        if (moveItemInChest == null)
            moveItemInChest = (delegate* unmanaged<AgentFreeCompanyChest*, FFXIVClientStructs.FFXIV.Client.Game.InventoryType, uint, FFXIVClientStructs.FFXIV.Client.Game.InventoryType, uint, void>)ECommons.DalamudServices.Svc.SigScanner.ScanText(MoveItemInChestSig);
        moveItemInChest((AgentFreeCompanyChest*)Unsafe.AsPointer(ref this), sourceInventory, sourceSlot, destinationInventory, destinationSlot);
    }
}
