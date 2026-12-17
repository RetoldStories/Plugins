// Validated address of the replacement server. The game constructs its https
// URLs from a bare host and an optional port and silently discards any other
// URL component. The address is therefore restricted to scheme, host and port,
// so that a misconfiguration is reported instead of being ignored.
using System;

namespace Cgls.Redirect;

internal sealed class ServerAddress
{
  private ServerAddress(string host)
  {
    Host = host;
  }

  /// <summary>
  /// Gets the host, followed by the port if it differs from 443, in the form
  /// the game's connection data expects.
  /// </summary>
  public string Host { get; }

  /// <summary>Gets the URL of the server's log endpoint.</summary>
  public string LogUrl => "https://" + Host + "/cgls/log";

  /// <summary>Parses and validates the configured server URL.</summary>
  /// <param name="url">
  /// An absolute https URL, for example https://127.0.0.1:8443.
  /// </param>
  /// <returns>The address reduced to host and optional port.</returns>
  /// <exception cref="FormatException">
  /// The URL is not absolute, does not use https, or contains a user name,
  /// path, query or fragment.
  /// </exception>
  public static ServerAddress Parse(string url)
  {
    if (!Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri))
    {
      throw new FormatException(
        "'" + url + "' is not an address such as https://127.0.0.1"
      );
    }

    if (uri.Scheme != Uri.UriSchemeHttps)
    {
      throw new FormatException("'" + url + "' must start with https://");
    }

    if (
      uri.UserInfo.Length > 0
      || uri.AbsolutePath != "/"
      || uri.Query.Length > 0
      || uri.Fragment.Length > 0
    )
    {
      throw new FormatException(
        "'" + url + "' must be only scheme, host and port"
      );
    }

    return new ServerAddress(
      uri.IsDefaultPort ? uri.Host : uri.Host + ":" + uri.Port
    );
  }
}
