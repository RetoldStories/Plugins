// Hosts the LogSender coroutine on a dedicated GameObject that is hidden and
// persists across scene loads. This decouples log forwarding from BepInEx's
// manager object, which some games disable or destroy. A warning is logged
// when the host object is disabled, since forwarding stops at that point.
using BepInEx.Logging;
using UnityEngine;

namespace Cgls.Redirect.Logging;

internal sealed class LogRunner : MonoBehaviour
{
  private ManualLogSource? log;

  /// <summary>
  /// Creates the host object and starts the sender's coroutine, which runs for
  /// the lifetime of the game.
  /// </summary>
  /// <param name="sender">The sender whose coroutine is started.</param>
  /// <param name="log">The plugin's log source, for status messages.</param>
  public static void Start(LogSender sender, ManualLogSource log)
  {
    var host = new GameObject("CGLS log forwarding")
    {
      hideFlags = HideFlags.HideAndDontSave,
    };
    DontDestroyOnLoad(host);
    var runner = host.AddComponent<LogRunner>();
    runner.log = log;
    runner.StartCoroutine(sender.Run());
  }

  /// <summary>
  /// Logs a warning when Unity disables or destroys the host object, which
  /// terminates the coroutine.
  /// </summary>
  private void OnDisable()
  {
    log?.LogWarning(
      "Log forwarding stopped: its GameObject was disabled or destroyed"
    );
  }
}
