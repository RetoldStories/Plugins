// Transmits the queued lines to the server once per second, as a coroutine
// hosted by LogRunner. UnityWebRequest validates certificates against the
// Windows certificate store, as the game's own requests do, so no additional
// trust configuration is required. A failed batch is returned to the queue and
// retried with exponential backoff (at most every 30 s), so entries logged
// before the server became reachable are still delivered. Status messages are
// logged only on state transitions (first successful batch, failure,
// recovery), so the sender does not continuously feed its own queue.
using System;
using System.Collections;
using System.Text;
using BepInEx.Logging;
using UnityEngine;
using UnityEngine.Networking;

namespace Cgls.Redirect.Logging;

internal sealed class LogSender
{
  private const int MaxBatch = 1000;
  private const float Interval = 1f;
  private const float MaxInterval = 30f;

  private readonly LogQueue queue;
  private readonly string url;
  private readonly ManualLogSource log;

  /// <summary>Initializes a new sender.</summary>
  /// <param name="queue">The queue to transmit.</param>
  /// <param name="url">The URL of the server's log endpoint.</param>
  /// <param name="log">The plugin's log source, for status messages.</param>
  public LogSender(LogQueue queue, string url, ManualLogSource log)
  {
    this.queue = queue;
    this.url = url;
    this.log = log;
  }

  /// <summary>
  /// Transmits queued batches until the game terminates.
  /// </summary>
  /// <returns>The coroutine to be started by Unity.</returns>
  public IEnumerator Run()
  {
    log.LogInfo("Log forwarding started");
    var wait = Interval;
    var sent = false;
    var failing = false;
    while (true)
    {
      yield return new WaitForSecondsRealtime(wait);
      var batch = queue.Take(MaxBatch);
      if (batch.Count == 0)
      {
        continue;
      }

      var body = Encoding.UTF8.GetBytes(string.Join("\n", batch) + "\n");
      using var request = new UnityWebRequest(
        url,
        UnityWebRequest.kHttpVerbPOST
      )
      {
        uploadHandler = new UploadHandlerRaw(body),
        downloadHandler = new DownloadHandlerBuffer(),
        timeout = 10,
      };
      request.SetRequestHeader("Content-Type", "text/plain; charset=utf-8");
      yield return request.SendWebRequest();

      if (request.result == UnityWebRequest.Result.Success)
      {
        if (!sent || failing)
        {
          log.LogInfo(
            (
              failing
                ? "Log forwarding works again"
                : "Log forwarding: first batch sent"
            )
              + " ("
              + batch.Count
              + " entries)"
          );
        }

        wait = Interval;
        sent = true;
        failing = false;
        continue;
      }

      queue.PutBack(batch);
      wait = Math.Min(wait * 2, MaxInterval);
      if (!failing)
      {
        log.LogWarning(
          "Log forwarding failed: "
            + request.result
            + ", "
            + request.error
            + " (HTTP "
            + request.responseCode
            + "); retrying"
        );
      }

      failing = true;
    }
  }
}
