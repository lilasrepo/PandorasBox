using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Threading.Tasks;
using Dalamud.Game.Command;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using Dalamud.Utility;
using KamiToolKit.Core.Primitives;
using KamiToolKit.Internal.Classes;
using Serilog.Events;

namespace KamiToolKit;

/// <summary>
/// Primary entry point for KamiToolKit, contains initialization and disposal code.
/// </summary>
public static class KamiToolKitLibrary {
    private const string NodeDataShareKey = "TypeMappedCustomNodes";

    /// <summary>
    /// Gets the <see cref="IDalamudPluginInterface"/> used for KamiToolKit.
    /// This can be accessed anytime after <see cref="InitializeAsync"/> has been called.
    /// </summary>
    public static IDalamudPluginInterface PluginInterface { get; private set; } = null!;

    internal static ConcurrentDictionary<nint, Type>? AllocatedNodes;

    internal static string? DefaultWindowSubtitle;

    internal static Experimental Experimental = new();

    internal static ResourceManager? ResourceManager;
    internal static CultureInfo? CurrentCulture;

    /// <summary>
    /// Main initialization method for KamiToolKit. This method is required to be invoked before any KamiToolKit features are used.
    /// Failure to do so will not result in any direct warnings, but will result in undefined behavior.
    /// </summary>
    public static async Task InitializeAsync(IDalamudPluginInterface pluginInterface, string? defaultWindowSubtitle = null) {
        DefaultWindowSubtitle = defaultWindowSubtitle;
        PluginInterface = pluginInterface;

        IGameInteropProvider.Get().InitializeFromAttributes(Experimental);

        // Create node data share
        AllocatedNodes = PluginInterface.GetOrCreateData(NodeDataShareKey, () => new ConcurrentDictionary<nint, Type>());

        // Force enable Verbose so that users are able to get advanced logging information on request.
        IPluginLog.Get().MinimumLogLevel = LogEventLevel.Verbose;

        IPluginLog.Get().Info($"KamiToolKit initialized for {PluginInterface.InternalName} Default SubTitle: '{defaultWindowSubtitle}'");

        await Task.CompletedTask;
    }

    /// <summary>
    /// Sets the resource manager that KTK will use to resolve enums.
    /// </summary>
    public static void SetResourceManager(ResourceManager resourceManager) {
        ResourceManager = resourceManager;
    }

    /// <summary>
    /// Sets the current culture that KTK will use to resolve enums.
    /// </summary>
    public static void SetCurrentCulture(CultureInfo culture) {
        CurrentCulture = culture;
    }

    /// <summary>
    /// Disposes KamiToolKit resources.
    /// </summary>
    public static void Dispose() {
        if (!ThreadSafety.IsMainThread) {
            IPluginLog.Get().Error("Error, KamiToolKit tried to dispose while not on the main thread. Use DisposeAsync instead.");
            return;
        }

        NodeBase.WarnLeakedNodes();

        NodeBase.DisposeNodes();

        PluginInterface.RelinquishData(NodeDataShareKey);
    }

    /// <summary>
    /// Disposes KamiToolkit resources async.
    /// </summary>
    public static async Task DisposeAsync() {
        NodeBase.WarnLeakedNodes();

        await NodeBase.DisposeNodesAsync();

        PluginInterface.RelinquishData(NodeDataShareKey);
    }
}
