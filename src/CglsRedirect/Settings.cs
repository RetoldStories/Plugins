// The plugin's settings, stored in BepInEx\config\cgls.redirect.cfg. BepInEx
// creates the file with default values on the first start. Values are
// validated where they are used (see ServerAddress).
using BepInEx.Configuration;
using Cgls.Redirect.Logging;

namespace Cgls.Redirect;

internal sealed class Settings
{
  /// <summary>Gets the configured server URL, not yet validated.</summary>
  public string Url { get; private set; } = "";

  /// <summary>
  /// Gets a value indicating whether log forwarding is enabled.
  /// </summary>
  public bool ForwardLog { get; private set; }

  /// <summary>Gets the minimum severity of forwarded log entries.</summary>
  public ForwardLevel LogLevel { get; private set; }

  /// <summary>
  /// Reads the settings from the plugin's configuration file and adds missing
  /// entries with their default values.
  /// </summary>
  /// <param name="config">The plugin's configuration file.</param>
  /// <returns>The current settings.</returns>
  public static Settings Bind(ConfigFile config)
  {
    return new Settings
    {
      Url = config
        .Bind(
          "Server",
          "Url",
          "https://127.0.0.1",
          "The server's address with scheme and port, for example "
            + "https://127.0.0.1:8443. Only https works: the game asks for it."
        )
        .Value,
      ForwardLog = config
        .Bind(
          "Log",
          "Forward",
          true,
          "Forward the game's log to <Url>/cgls/log while the game runs."
        )
        .Value,
      LogLevel = config
        .Bind("Log", "Level", ForwardLevel.Info, "The lowest level forwarded.")
        .Value,
    };
  }
}
