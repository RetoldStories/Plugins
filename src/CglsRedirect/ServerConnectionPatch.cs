// Redirects all of the game's connections to the replacement server. Every
// host the game contacts (web application, API, catalogs, asset bundles) is
// taken from Zero.Config.Environment.GetServerConnectionData, so a single
// Harmony postfix on that method covers all of them. The game continues to
// use https; the server certificate must therefore be issued for the
// configured host.
using HarmonyLib;
using Zero.Config;

namespace Cgls.Redirect;

[HarmonyPatch(typeof(Environment), "GetServerConnectionData")]
internal static class ServerConnectionPatch
{
  private static string host = "";

  /// <summary>
  /// Applies the patch, so that every connection of the game uses the given
  /// host.
  /// </summary>
  /// <param name="harmony">The Harmony instance that owns the patch.</param>
  /// <param name="serverHost">The host, with an optional port.</param>
  public static void Apply(Harmony harmony, string serverHost)
  {
    host = serverHost;
    harmony.CreateClassProcessor(typeof(ServerConnectionPatch)).Patch();
    // The game may have cached its connection data before the plugin was
    // loaded; resetting the connection type forces it to be re-read.
    Environment.SetServerConnectionType(ServerConnectionType.Production);
  }

  /// <summary>
  /// Replaces the API and CDN host in the game's connection data with the
  /// configured host.
  /// </summary>
  /// <param name="__result">
  /// The connection data returned by the original method.
  /// </param>
  private static void Postfix(ref ServerConnectionData? __result)
  {
    if (__result == null)
    {
      return;
    }

    __result = new ServerConnectionData(
      __result.ServerConnectionType,
      host,
      host,
      __result.AccessToken,
      __result.CDNAccessToken,
      __result.SnsUserIdKeySuffix
    );
  }
}
