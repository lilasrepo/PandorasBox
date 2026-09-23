using AllaganLib.GameSheets.Service;
using Dalamud.Game.Command;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin;
using ECommons;
using ECommons.DalamudServices;
using PandorasBox.Features;
using PandorasBox.FeaturesSetup;
using PandorasBox.IPC;
using PandorasBox.UI;
using PunishLib;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace PandorasBox;

public class PandorasBox : IDalamudPlugin
{
    public string Name => "Pandora's Box";
    private const string CommandName = "/pandora";
    internal WindowSystem Ws;
    internal MainWindow MainWindow;
    internal static SheetManager? sheetManager;

    public static PandorasBox P { get; private set; } = null!;
    public static Configuration Config { get; private set; } = null!;

    public List<FeatureProvider> FeatureProviders = [];
    private FeatureProvider provider;
    public IEnumerable<BaseFeature> Features => FeatureProviders.Where(x => !x.Disposed).SelectMany(x => x.Features).OrderBy(x => x.Name);
    public PandorasBox(IDalamudPluginInterface pluginInterface, IFramework framework)
    {
        P = this;
        Ws = new();
        MainWindow = new();
        provider = new FeatureProvider(Assembly.GetExecutingAssembly());
        _ = framework.RunOnFrameworkThread(() =>
        {
            ECommonsMain.Init(pluginInterface, P, ECommons.Module.All);
            // porting-note(api13): AllaganLib.GameSheets 2.x (upstream) is net10-only, so TC stays on 1.3.12,
            // whose SheetManager ctor takes no plugin interface. DisableKnownGlam reads its ItemInfoCache
            // (outfit detection), so it must be built -- the api12-era note that skipped it was wrong.
            sheetManager = new(Svc.Data.GameData, new()
            {
                BuildItemInfoCache = true,
            });
            Initialize();
        });
    }

    private void Initialize()
    {
        PunishLibMain.Init(Svc.PluginInterface, "Pandora's Box", new AboutPlugin() { Sponsor = "https://ko-fi.com/taurenkey" });

        Ws.AddWindow(MainWindow);
        Config = Svc.PluginInterface.GetPluginConfig() as Configuration ?? new Configuration();
        Config.Initialize(Svc.PluginInterface);

        _ = Svc.Commands.AddHandler(CommandName, new CommandInfo(OnCommand)
        {
            HelpMessage = "Opens the Pandora menu.",
            ShowInHelp = true
        });

        Svc.PluginInterface.UiBuilder.Draw += Ws.Draw;
        Svc.PluginInterface.UiBuilder.OpenConfigUi += DrawConfigUI;
        PandoraIPC.Init();
        Events.Init();
        provider.LoadFeatures();
        FeatureProviders.Add(provider);
    }


    public void Dispose()
    {
        Svc.Commands.RemoveHandler(CommandName);
        foreach (var f in Features.Where(x => x is not null && x.Enabled))
        {
            f.Disable();
            f.Dispose();
        }

        provider.UnloadFeatures();

        Svc.PluginInterface.UiBuilder.Draw -= Ws.Draw;
        Svc.PluginInterface.UiBuilder.OpenConfigUi -= DrawConfigUI;
        Ws.RemoveAllWindows();
        ECommonsMain.Dispose();
        PunishLibMain.Dispose();
        FeatureProviders.Clear();
        PandoraIPC.Dispose();
        Events.Disable();
        sheetManager?.Dispose();
    }

    private void OnCommand(string command, string args)
    {
        MainWindow.IsOpen = !MainWindow.IsOpen;
    }

    public void DrawConfigUI()
    {
        MainWindow.IsOpen = !MainWindow.IsOpen;
    }
}

