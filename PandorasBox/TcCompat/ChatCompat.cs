using Dalamud.Game.Text;
using Dalamud.Game.Text.SeStringHandling;
using Dalamud.Plugin.Services;
using ECommons.DalamudServices;
using Lumina.Text.ReadOnly;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using LogMessageSheet = Lumina.Excel.Sheets.LogMessage;

namespace PandorasBox;

// porting-note(api13): upstream's chat features take Dalamud API15's IHandleableChatMessage overload of
// IChatGui.ChatMessage and the IChatGui.LogMessage event (ILogMessage, which hands over the LogMessage row
// id). api13 has only the classic ChatMessage delegate. This TC-only shim gives upstream's handler bodies
// the shape they expect, so the feature files differ from upstream only in their subscribe lines.
// The log id is recovered by matching the rendered text against the LogMessage row's text, with every
// macro (name, number, ...) in the row treated as a wildcard. TODO(api13): runtime-verify that the two ids
// in use (AutoOpenChests 3757, AutoInteractGathering 7777) match on the TC client.
public interface IHandleableChatMessage
{
    XivChatType LogKind { get; }
    SeString Sender { get; }
    SeString Message { get; }
}

public interface ILogMessage
{
    uint LogMessageId { get; }
}

internal sealed record TcChatMessage(XivChatType LogKind, SeString Sender, SeString Message) : IHandleableChatMessage;

internal sealed record TcLogMessage(uint LogMessageId) : ILogMessage;

public static class TcChat
{
    private static readonly Dictionary<Delegate, IChatGui.OnMessageDelegate> Adapters = [];
    private static readonly Dictionary<uint, Regex?> Patterns = [];

    public static void Subscribe(Action<IHandleableChatMessage> handler)
    {
        if (Adapters.ContainsKey(handler)) return;
        IChatGui.OnMessageDelegate adapter = (XivChatType type, int _, ref SeString sender, ref SeString message, ref bool _) =>
        {
            try
            {
                // api15's LogKind is the bare chat kind; api13 hands over the kind with its source bits.
                handler(new TcChatMessage((XivChatType)((int)type & 0x7F), sender, message));
            }
            catch (Exception e)
            {
                Svc.Log.Error(e, "[TcChat] chat handler failed");
            }
        };
        Adapters[handler] = adapter;
        Svc.Chat.ChatMessage += adapter;
    }

    // The ids the handler reacts to have to be named here: api13 never tells us which row a line came from.
    public static void Subscribe(Action<ILogMessage> handler, params uint[] logMessageIds)
    {
        if (Adapters.ContainsKey(handler)) return;
        IChatGui.OnMessageDelegate adapter = (XivChatType _, int _, ref SeString _, ref SeString message, ref bool _) =>
        {
            try
            {
                var text = message.TextValue;
                foreach (var id in logMessageIds)
                {
                    if (PatternFor(id) is { } rx && rx.IsMatch(text))
                    {
                        handler(new TcLogMessage(id));
                        return;
                    }
                }
            }
            catch (Exception e)
            {
                Svc.Log.Error(e, "[TcChat] log-message handler failed");
            }
        };
        Adapters[handler] = adapter;
        Svc.Chat.ChatMessage += adapter;
    }

    public static void Unsubscribe(Delegate handler)
    {
        if (!Adapters.Remove(handler, out var adapter)) return;
        Svc.Chat.ChatMessage -= adapter;
    }

    private static Regex? PatternFor(uint id)
    {
        if (Patterns.TryGetValue(id, out var cached)) return cached;
        Regex? rx = null;
        if (Svc.Data.GetExcelSheet<LogMessageSheet>().TryGetRow(id, out var row))
        {
            var sb = new StringBuilder("^");
            var any = false;
            foreach (var payload in row.Text)
            {
                if (payload.Type == ReadOnlySePayloadType.Text)
                {
                    sb.Append(Regex.Escape(Encoding.UTF8.GetString(payload.Body.Span)));
                    any = true;
                }
                else if (sb.Length < 4 || sb.ToString(sb.Length - 3, 3) != ".*?")
                {
                    sb.Append(".*?");
                }
            }
            sb.Append('$');
            if (any) rx = new Regex(sb.ToString(), RegexOptions.Singleline | RegexOptions.CultureInvariant);
        }
        Patterns[id] = rx;
        return rx;
    }
}
