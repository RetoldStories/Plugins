// Receives every BepInEx log entry, including the game's Unity log (BepInEx
// setting UnityLogListening, enabled by default), and queues the entries that
// meet the configured minimum severity. BepInEx may invoke the listener from
// any thread.
using System;
using BepInEx.Logging;

namespace Cgls.Redirect.Logging;

internal sealed class LogListener : ILogListener
{
  private readonly LogQueue queue;
  private readonly ForwardLevel lowest;

  /// <summary>Initializes a new listener.</summary>
  /// <param name="queue">The queue that receives the formatted lines.</param>
  /// <param name="lowest">The minimum severity of forwarded entries.</param>
  public LogListener(LogQueue queue, ForwardLevel lowest)
  {
    this.queue = queue;
    this.lowest = lowest;
  }

  /// <summary>
  /// Formats the entry and adds it to the queue if its severity meets the
  /// configured minimum.
  /// </summary>
  /// <param name="sender">The object that raised the event.</param>
  /// <param name="eventArgs">The log entry.</param>
  public void LogEvent(object sender, LogEventArgs eventArgs)
  {
    if (!lowest.Forwards(eventArgs.Level))
    {
      return;
    }

    queue.Add(
      LogLine.Format(
        DateTime.Now,
        eventArgs.Level.ToString(),
        eventArgs.Source.SourceName,
        Convert.ToString(eventArgs.Data)
      )
    );
  }

  /// <summary>
  /// Releases no resources; the queue is owned by the plugin.
  /// </summary>
  public void Dispose() { }
}
