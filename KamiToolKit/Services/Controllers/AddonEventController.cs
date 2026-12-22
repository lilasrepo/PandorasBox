using System;
using System.Threading.Tasks;
using Dalamud.Game.Addon.Lifecycle;
using Dalamud.Game.Addon.Lifecycle.AddonArgTypes;
using Dalamud.Plugin.Services;
using KamiToolKit.Core.Interfaces;
using KamiToolKit.Internal.Classes;

namespace KamiToolKit.Services.Controllers;

/// <summary>
/// Shared lifecycle event handling for addon controllers.
/// </summary>
public abstract class AddonEventController<T> : IAddonEventController<T> where T : unmanaged {

    /// <inheritdoc/>
    public abstract void Enable();

    /// <inheritdoc/>
    public abstract Task EnableAsync();

    /// <inheritdoc/>
    public abstract void Disable();

    /// <inheritdoc/>
    public abstract Task DisableAsync();

    /// <inheritdoc/>
    public void Toggle(bool shouldEnable) {
        if (shouldEnable) {
            Enable();
        }
        else {
            Disable();
        }
    }

    /// <inheritdoc/>
    public async Task ToggleAsync(bool shouldEnable) {
        if (shouldEnable) {
            await EnableAsync();
        }
        else {
            await DisableAsync();
        }
    }

    /// <inheritdoc/>
    public IAddonEventController<T>.AddonControllerEvent? OnPostSetup { get; init; }

    // porting-note(api13): the names KamiToolKit 3.0.28 used, which PandorasBox is written against.
    public IAddonEventController<T>.AddonControllerEvent? OnSetup { init => OnPostSetup = value; }
    public IAddonEventController<T>.AddonControllerEvent? OnUpdate { init => OnPostUpdate = value; }
    public IAddonEventController<T>.AddonControllerEvent? OnRefresh {
        init {
            OnPostRefresh = value;
            OnPostRequestedUpdate = value;
        }
    }

    /// <inheritdoc/>
    public IAddonEventController<T>.AddonControllerEvent? OnFinalize { get; init; }

    /// <inheritdoc/>
    public IAddonEventController<T>.AddonControllerEvent? OnPreSetup { get; init; }

    /// <inheritdoc/>
    public IAddonEventController<T>.AddonControllerEvent? OnPreRefresh { get; init; }

    /// <inheritdoc/>
    public IAddonEventController<T>.AddonControllerEvent? OnPostRefresh { get; init; }

    /// <inheritdoc/>
    public IAddonEventController<T>.AddonControllerEvent? OnPreRequestedUpdate { get; init; }

    /// <inheritdoc/>
    public IAddonEventController<T>.AddonControllerEvent? OnPostRequestedUpdate { get; init; }

    /// <inheritdoc/>
    public IAddonEventController<T>.AddonControllerEvent? OnPostUpdate { get; init; }

    /// <inheritdoc/>
    public IAddonEventController<T>.AddonControllerEvent? OnPreUpdate { get; init; }

    /// <inheritdoc/>
    public IAddonEventController<T>.AddonControllerEvent? OnPostDraw { get; init; }

    /// <inheritdoc/>
    public IAddonEventController<T>.AddonControllerEvent? OnPreDraw { get; init; }

    /// <inheritdoc/>
    public IAddonEventController<T>.AddonControllerEvent? OnPreReceiveEvent { get; init; }

    /// <inheritdoc/>
    public IAddonEventController<T>.AddonControllerEvent? OnPostReceiveEvent { get; init; }

    /// <summary>
    /// Registers configured lifecycle listeners for an addon.
    /// </summary>
    /// <param name="addonName">The addon name to listen to.</param>
    protected void RegisterListeners(string addonName) {
        foreach (var type in Enum.GetValues<AddonEvent>()) {
            if (HasEventHandler(type)) {
                IAddonLifecycle.Get().RegisterListener(type, addonName, OnAddonEvent);
            }
        }
    }

    /// <summary>
    /// Unregisters configured lifecycle listeners for an addon.
    /// </summary>
    /// <param name="addonName">The addon name to stop listening to.</param>
    protected void UnregisterListeners(string addonName) {
        foreach (var type in Enum.GetValues<AddonEvent>()) {
            if (HasEventHandler(type)) {
                IAddonLifecycle.Get().UnregisterListener(type, addonName, OnAddonEvent);
            }
        }
    }

    private unsafe void OnAddonEvent(AddonEvent type, AddonArgs args) {
        var addon = (T*)args.Addon.Address;

        if (type is not (AddonEvent.PreSetup or AddonEvent.PostSetup) && !args.Addon.IsReady) return;

        switch (type) {
            case AddonEvent.PreSetup:
                OnPreSetup?.Invoke(addon);
                return;

            case AddonEvent.PostSetup:
                OnPostSetup?.Invoke(addon);
                return;

            case AddonEvent.PreFinalize:
                OnFinalize?.Invoke(addon);
                return;

            case AddonEvent.PreRefresh:
                OnPreRefresh?.Invoke(addon);
                return;

            case AddonEvent.PostRefresh:
                OnPostRefresh?.Invoke(addon);
                return;

            case AddonEvent.PreRequestedUpdate:
                OnPreRequestedUpdate?.Invoke(addon);
                return;

            case AddonEvent.PostRequestedUpdate:
                OnPostRequestedUpdate?.Invoke(addon);
                return;

            case AddonEvent.PreUpdate:
                OnPreUpdate?.Invoke(addon);
                return;

            case AddonEvent.PostUpdate:
                OnPostUpdate?.Invoke(addon);
                return;

            case AddonEvent.PreDraw:
                OnPreDraw?.Invoke(addon);
                return;

            case AddonEvent.PostDraw:
                OnPostDraw?.Invoke(addon);
                return;

            case AddonEvent.PreReceiveEvent:
                OnPreReceiveEvent?.Invoke(addon);
                return;

            case AddonEvent.PostReceiveEvent:
                OnPostReceiveEvent?.Invoke(addon);
                return;

        }
    }

    private bool HasEventHandler(AddonEvent type) => type switch {
        AddonEvent.PreSetup => OnPreSetup is not null,
        AddonEvent.PostSetup => OnPostSetup is not null,
        AddonEvent.PreFinalize => OnFinalize is not null,
        AddonEvent.PreRefresh => OnPreRefresh is not null,
        AddonEvent.PostRefresh => OnPostRefresh is not null,
        AddonEvent.PreRequestedUpdate => OnPreRequestedUpdate is not null,
        AddonEvent.PostRequestedUpdate => OnPostRequestedUpdate is not null,
        AddonEvent.PreUpdate => OnPreUpdate is not null,
        AddonEvent.PostUpdate => OnPostUpdate is not null,
        AddonEvent.PreDraw => OnPreDraw is not null,
        AddonEvent.PostDraw => OnPostDraw is not null,
        AddonEvent.PreReceiveEvent => OnPreReceiveEvent is not null,
        AddonEvent.PostReceiveEvent => OnPostReceiveEvent is not null,
        _ => false,
    };
}
