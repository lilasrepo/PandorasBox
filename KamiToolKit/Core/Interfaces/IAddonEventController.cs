using System.Threading.Tasks;

namespace KamiToolKit.Core.Interfaces;

/// <summary>
/// Interface representing the functions expected of various AddonEvent Controllers.
/// </summary>
public unsafe interface IAddonEventController<T> where T : unmanaged {

    /// <summary>
    /// Enable the events for this AddonEvent Controller.
    /// </summary>
    void Enable();

    /// <summary>
    /// Enable the events for this AddonEvent Controller asynchronously.
    /// </summary>
    /// <remarks>
    /// The actual enable will be delayed by one game tick.
    /// </remarks>
    Task EnableAsync();

    /// <summary>
    /// Disable/Disposes the events for this AddonEvent Controller.
    /// </summary>
    void Disable();

    /// <summary>
    /// Disable the events for this AddonEvent Controller asynchronously.
    /// </summary>
    /// <remarks>
    /// The actual disable will be delayed by one game tick.
    /// </remarks>
    Task DisableAsync();

    /// <summary>
    /// Sets the controllers state to the specified state.
    /// </summary>
    void Toggle(bool shouldEnable);

    /// <summary>
    /// Sets the controllers state to the specified state asynchronously.
    /// </summary>
    Task ToggleAsync(bool shouldEnable);

    /// <summary>
    /// Standard delegate method used for all AddonController Events.
    /// </summary>
    delegate void AddonControllerEvent(T* addon);

    /// <summary>
    /// Called before the addon begins setup.
    /// </summary>
    AddonControllerEvent? OnPreSetup { get; init; }

    /// <summary>
    /// Called when the addon finishes setting up, or immediately if the addon is already setup.
    /// </summary>
    AddonControllerEvent? OnPostSetup { get; init; }

    /// <summary>
    /// Called before the addon begins to finalize.
    /// </summary>
    AddonControllerEvent? OnFinalize { get; init; }

    /// <summary>
    /// Called before addon Refresh.
    /// </summary>
    AddonControllerEvent? OnPreRefresh { get; init; }

    /// <summary>
    /// Called after addon Refresh.
    /// </summary>
    AddonControllerEvent? OnPostRefresh { get; init; }

    /// <summary>
    /// Called before addon RequestedUpdate.
    /// </summary>
    AddonControllerEvent? OnPreRequestedUpdate { get; init; }

    /// <summary>
    /// Called after addon RequestedUpdate.
    /// </summary>
    AddonControllerEvent? OnPostRequestedUpdate { get; init; }

    /// <summary>
    /// Called before addon Update.
    /// </summary>
    AddonControllerEvent? OnPreUpdate { get; init; }

    /// <summary>
    /// Called after addon Update.
    /// </summary>
    AddonControllerEvent? OnPostUpdate { get; init; }

    /// <summary>
    /// Called before addon draw.
    /// </summary>
    AddonControllerEvent? OnPreDraw { get; init; }

    /// <summary>
    /// Called after addon draw.
    /// </summary>
    AddonControllerEvent? OnPostDraw { get; init; }

    /// <summary>
    /// Called before addon receives an event.
    /// </summary>
    AddonControllerEvent? OnPreReceiveEvent { get; init; }

    /// <summary>
    /// Called after addon receives an event.
    /// </summary>
    AddonControllerEvent? OnPostReceiveEvent { get; init; }

}
