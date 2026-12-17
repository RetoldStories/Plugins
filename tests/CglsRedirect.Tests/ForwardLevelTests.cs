using BepInEx.Logging;
using Cgls.Redirect.Logging;
using Xunit;

namespace Cgls.Redirect.Tests;

public sealed class ForwardLevelTests
{
  [Theory]
  [InlineData(ForwardLevel.Debug, LogLevel.Debug, true)]
  [InlineData(ForwardLevel.Info, LogLevel.Debug, false)]
  [InlineData(ForwardLevel.Info, LogLevel.Message, true)]
  [InlineData(ForwardLevel.Info, LogLevel.Info, true)]
  [InlineData(ForwardLevel.Message, LogLevel.Info, false)]
  [InlineData(ForwardLevel.Message, LogLevel.Message, true)]
  [InlineData(ForwardLevel.Warning, LogLevel.Message, false)]
  [InlineData(ForwardLevel.Warning, LogLevel.Warning, true)]
  [InlineData(ForwardLevel.Error, LogLevel.Warning, false)]
  [InlineData(ForwardLevel.Error, LogLevel.Error, true)]
  [InlineData(ForwardLevel.Error, LogLevel.Fatal, true)]
  [InlineData(ForwardLevel.Fatal, LogLevel.Error, false)]
  [InlineData(ForwardLevel.Fatal, LogLevel.Fatal, true)]
  [InlineData(ForwardLevel.Warning, LogLevel.Error | LogLevel.Info, false)]
  public void ForwardsTheLevelAndAbove(
    ForwardLevel lowest,
    LogLevel level,
    bool forwarded
  )
  {
    Assert.Equal(forwarded, lowest.Forwards(level));
  }
}
