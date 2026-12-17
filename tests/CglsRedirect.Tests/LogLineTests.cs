using System;
using Cgls.Redirect.Logging;
using Xunit;

namespace Cgls.Redirect.Tests;

public sealed class LogLineTests
{
  private static readonly DateTime Time = new(2026, 12, 13, 9, 5, 7, 42);

  [Fact]
  public void SeparatesTheFieldsWithTabs()
  {
    Assert.Equal(
      "2026-12-13 09:05:07.042\tInfo\tUnity Log\tloaded",
      LogLine.Format(Time, "Info", "Unity Log", "loaded")
    );
  }

  [Fact]
  public void KeepsAnEntryOnOneLine()
  {
    var line = LogLine.Format(
      Time,
      "Error",
      "a\tb",
      "first\r\nsecond\nthird\rfourth \\ end"
    );

    Assert.Equal(
      "2026-12-13 09:05:07.042\tError\ta\\tb\tfirst\\nsecond\\nthird\\nfourth \\\\ end",
      line
    );
  }

  [Fact]
  public void WritesMissingFieldsEmpty()
  {
    Assert.Equal(
      "2026-12-13 09:05:07.042\tDebug\t\t",
      LogLine.Format(Time, "Debug", null, null)
    );
  }
}
