// Wire format of POST /cgls/log. Each log entry is transmitted as one line of
// four tab-separated fields: time, level, source and message. Backslashes,
// tabs and line breaks within a field are escaped as \\, \t and \n, which
// guarantees that an entry never spans more than one line.
using System;
using System.Globalization;

namespace Cgls.Redirect.Logging;

internal static class LogLine
{
  /// <summary>
  /// Formats a log entry as a line of the wire format, without the trailing
  /// line break.
  /// </summary>
  /// <param name="time">The time the entry was logged.</param>
  /// <param name="level">The name of the entry's log level.</param>
  /// <param name="source">The name of the log source, if any.</param>
  /// <param name="message">The message text, if any.</param>
  /// <returns>The formatted line.</returns>
  public static string Format(
    DateTime time,
    string level,
    string? source,
    string? message
  )
  {
    return time.ToString(
        "yyyy-MM-dd HH:mm:ss.fff",
        CultureInfo.InvariantCulture
      )
      + "\t"
      + level
      + "\t"
      + Escape(source)
      + "\t"
      + Escape(message);
  }

  /// <summary>
  /// Escapes backslashes, tabs and line breaks, so that the text fits into a
  /// single field.
  /// </summary>
  /// <param name="text">The text to escape; null is treated as empty.</param>
  /// <returns>The escaped text.</returns>
  private static string Escape(string? text)
  {
    return (text ?? "")
      .Replace("\\", "\\\\")
      .Replace("\t", "\\t")
      .Replace("\r\n", "\\n")
      .Replace("\n", "\\n")
      .Replace("\r", "\\n");
  }
}
