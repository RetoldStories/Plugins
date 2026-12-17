using System;
using Xunit;

namespace Cgls.Redirect.Tests;

public sealed class ServerAddressTests
{
  [Theory]
  [InlineData("https://127.0.0.1", "127.0.0.1")]
  [InlineData("https://127.0.0.1/", "127.0.0.1")]
  [InlineData("https://127.0.0.1:443", "127.0.0.1")]
  [InlineData("https://127.0.0.1:8443", "127.0.0.1:8443")]
  [InlineData("  https://example.test  ", "example.test")]
  public void KeepsOnlyWhatTheGameUses(string url, string host)
  {
    var address = ServerAddress.Parse(url);

    Assert.Equal(host, address.Host);
    Assert.Equal("https://" + host + "/cgls/log", address.LogUrl);
  }

  [Theory]
  [InlineData("")]
  [InlineData("127.0.0.1")]
  [InlineData("http://127.0.0.1")]
  [InlineData("https://127.0.0.1/api")]
  [InlineData("https://127.0.0.1/?x=1")]
  [InlineData("https://127.0.0.1/#top")]
  [InlineData("https://user@127.0.0.1")]
  public void RefusesWhatTheGameWouldDrop(string url)
  {
    Assert.Throws<FormatException>(() => ServerAddress.Parse(url));
  }
}
