// Minimum severity of forwarded log entries (setting Log.Level). The values
// correspond one-to-one to the BepInEx log levels, ordered from least to most
// severe.
using BepInEx.Logging;

namespace Cgls.Redirect.Logging;

public enum ForwardLevel
{
  Debug,
  Info,
  Message,
  Warning,
  Error,
  Fatal,
}

internal static class ForwardLevelExtensions
{
  /// <summary>
  /// Determines whether an entry of the given BepInEx level is forwarded.
  /// </summary>
  /// <param name="lowest">The configured minimum severity.</param>
  /// <param name="level">The level of the log entry.</param>
  /// <returns>
  /// True if the entry's severity is at least the configured minimum.
  /// </returns>
  public static bool Forwards(this ForwardLevel lowest, LogLevel level)
  {
    return Rank(level) >= lowest;
  }

  /// <summary>
  /// Maps a BepInEx log level to the corresponding severity.
  /// </summary>
  /// <param name="level">The BepInEx log level.</param>
  /// <returns>
  /// The corresponding severity; unknown and combined levels are treated as
  /// Info.
  /// </returns>
  private static ForwardLevel Rank(LogLevel level)
  {
    return level switch
    {
      LogLevel.Fatal => ForwardLevel.Fatal,
      LogLevel.Error => ForwardLevel.Error,
      LogLevel.Warning => ForwardLevel.Warning,
      LogLevel.Message => ForwardLevel.Message,
      LogLevel.Debug => ForwardLevel.Debug,
      _ => ForwardLevel.Info,
    };
  }
}
