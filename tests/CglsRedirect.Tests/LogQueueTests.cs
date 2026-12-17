using System.Collections.Generic;
using Cgls.Redirect.Logging;
using Xunit;

namespace Cgls.Redirect.Tests;

public sealed class LogQueueTests
{
  [Fact]
  public void TakesInOrderUpToTheBatchSize()
  {
    var queue = new LogQueue(10);
    queue.Add("a");
    queue.Add("b");
    queue.Add("c");

    Assert.Equal(["a", "b"], queue.Take(2));
    Assert.Equal(["c"], queue.Take(2));
    Assert.Empty(queue.Take(2));
  }

  [Fact]
  public void DropsTheOldestWhenFullAndSaysSo()
  {
    var queue = new LogQueue(2);
    queue.Add("a");
    queue.Add("b");
    queue.Add("c");

    var batch = queue.Take(10);

    Assert.Equal(3, batch.Count);
    Assert.EndsWith("1 entries dropped, queue full", batch[0]);
    Assert.Equal(["b", "c"], batch.GetRange(1, 2));
  }

  [Fact]
  public void PutsAFailedBatchBackInFront()
  {
    var queue = new LogQueue(10);
    queue.Add("a");
    queue.Add("b");
    var failed = queue.Take(2);
    queue.Add("c");

    queue.PutBack(failed);

    Assert.Equal(["a", "b", "c"], queue.Take(10));
  }

  [Fact]
  public void CountsWhatDoesNotFitBackAsDropped()
  {
    var queue = new LogQueue(2);
    queue.Add("a");
    queue.Add("b");
    var failed = queue.Take(2);
    queue.Add("c");
    queue.Add("d");

    queue.PutBack(failed);
    var batch = queue.Take(10);

    Assert.EndsWith("2 entries dropped, queue full", batch[0]);
    Assert.Equal(new List<string> { "c", "d" }, batch.GetRange(1, 2));
  }
}
