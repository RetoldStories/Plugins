// Plugin entry point. Reads the settings, redirects the game to the configured
// server and, if enabled, starts log forwarding. An invalid server address
// terminates the game, because continuing would connect it to the official
// server.
using System;
using BepInEx;
using Cgls.Redirect.Logging;
using HarmonyLib;
using UnityEngine;

namespace Cgls.Redirect;

// GUID, name and version are defined in the project file; PluginInfo is
// generated from it.
[BepInPlugin(
  PluginInfo.PLUGIN_GUID,
  PluginInfo.PLUGIN_NAME,
  PluginInfo.PLUGIN_VERSION
)]
public sealed class RedirectPlugin : BaseUnityPlugin
{
  // Maximum number of buffered log lines; sufficient for several minutes of
  // heavy logging while the server is unreachable.
  private const int LogQueueCapacity = 20000;

  /// <summary>
  /// Initializes the plugin; called by BepInEx after the plugin is loaded.
  /// </summary>
  private void Awake()
  {
    var settings = Settings.Bind(Config);
    ServerAddress server;
    try
    {
      server = ServerAddress.Parse(settings.Url);
    }
    catch (FormatException error)
    {
      Logger.LogFatal(
        "Server.Url in "
          + Config.ConfigFilePath
          + ": "
          + error.Message
          + ". The game is closed so that it does not reach the official "
          + "server."
      );
      Application.Quit();
      return;
    }

    if (settings.ForwardLog)
    {
      var queue = new LogQueue(LogQueueCapacity);
      BepInEx.Logging.Logger.Listeners.Add(
        new LogListener(queue, settings.LogLevel)
      );
      LogRunner.Start(new LogSender(queue, server.LogUrl, Logger), Logger);
    }

    ServerConnectionPatch.Apply(
      new Harmony(PluginInfo.PLUGIN_GUID),
      server.Host
    );
    Logger.LogInfo(
      "Server "
        + Zero.Config.Environment.Domain
        + ", CDN "
        + Zero.Config.Environment.URL
        + (
          settings.ForwardLog
            ? ", log to " + server.LogUrl + " from " + settings.LogLevel
            : ""
        )
    );
  }
}
