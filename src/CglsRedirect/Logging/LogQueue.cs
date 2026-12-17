// Thread-safe, bounded buffer of formatted log lines awaiting transmission.
// Producers may run on any thread; LogSender consumes on the main thread. The
// capacity limit prevents unbounded memory growth while the server is
// unreachable: on overflow the oldest line is discarded, and the next batch is
// prefixed with a count of discarded lines.
using System;
using System.Collections.Generic;

namespace Cgls.Redirect.Logging;

internal sealed class LogQueue
{
  private readonly LinkedList<string> lines = new();
  private readonly int capacity;
  private int dropped;

  /// <summary>Initializes a new, empty queue.</summary>
  /// <param name="capacity">The maximum number of lines held.</param>
  public LogQueue(int capacity)
  {
    this.capacity = capacity;
  }

  /// <summary>
  /// Appends a line, discarding the oldest line if the queue is full.
  /// </summary>
  /// <param name="line">The formatted log line.</param>
  public void Add(string line)
  {
    lock (lines)
    {
      if (lines.Count >= capacity)
      {
        lines.RemoveFirst();
        dropped++;
      }

      lines.AddLast(line);
    }
  }

  /// <summary>
  /// Removes up to <paramref name="max"/> lines from the front of the queue.
  /// </summary>
  /// <param name="max">The maximum number of queued lines to remove.</param>
  /// <returns>
  /// The removed lines in their original order, preceded by a warning line
  /// with the number of discarded lines if any were discarded since the last
  /// call.
  /// </returns>
  public List<string> Take(int max)
  {
    var batch = new List<string>();
    lock (lines)
    {
      if (dropped > 0)
      {
        batch.Add(
          LogLine.Format(
            DateTime.Now,
            "Warning",
            "CGLS log forwarding",
            dropped + " entries dropped, queue full"
          )
        );
        dropped = 0;
      }

      while (lines.First is { } first && batch.Count < max)
      {
        batch.Add(first.Value);
        lines.RemoveFirst();
      }
    }

    return batch;
  }

  /// <summary>
  /// Returns an unsent batch to the front of the queue, preserving its order.
  /// Lines that exceed the capacity are counted as discarded.
  /// </summary>
  /// <param name="batch">The batch returned by <see cref="Take"/>.</param>
  public void PutBack(List<string> batch)
  {
    lock (lines)
    {
      for (var i = batch.Count - 1; i >= 0; i--)
      {
        if (lines.Count >= capacity)
        {
          dropped++;
          continue;
        }

        lines.AddFirst(batch[i]);
      }
    }
  }
}
