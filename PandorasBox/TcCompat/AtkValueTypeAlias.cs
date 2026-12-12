// porting-note(api13): upstream spells FFXIVClientStructs' AtkValue type enum as AtkValueType (a global alias its
// newer ECommons provides); CS 6966 / ECommons 3.0.1.29 only have FFXIVClientStructs.FFXIV.Component.GUI.ValueType.
global using AtkValueType = FFXIVClientStructs.FFXIV.Component.GUI.ValueType;
